using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.EntityFramework;
using R505_TD1_v2.Models.Repository;
using SQLitePCL;

namespace R505_TD1_v2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IDataRepository<Product> _productManager;
        private readonly ProductsdbContext _context;

        public ProductController(IMapper mapper, IDataRepository<Product> manager, ProductsdbContext dbContext)
        {
            _mapper = mapper;
            _productManager = manager;
            _context = dbContext;
        }

        // GET: api/Product
        /// <summary>
        /// Recuperer la liste de tous les produits
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Renvoie toute la liste des produits</response>
        /// <response code="204">N'a pas trouvé la liste</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
        {
            IEnumerable<Product> result =  await _context.Products
                .Include(p => p.BrandNavigation)
                .Include(p => p.TypeProductNavigation)
                .ToListAsync();//_mapper.Map<IEnumerable<ProductDto>>(await _productManager.GetAllAsync());
            return new ActionResult<IEnumerable<ProductDto>>(_mapper.Map<IEnumerable<ProductDto>>(result));
        }

        // GET: api/Product/5
        /// <summary>
        /// Recupere un produit specifique par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du produit a recuperer</param>
        /// <returns>Une reponse HTTP contenant le produit correspondant à l'identifiant.</returns>
        /// <response code="200">Le produit a ete trouve et est retourné.</response>
        /// <response code="404">Aucun produit n'a ete trouve avec l'identifiant specifie.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDetailDTO>> GetById(int id)
        {
            var result = await  _context.Products
                .Include(p => p.BrandNavigation)       // charge la marque
                .Include(p => p.TypeProductNavigation) // charge le type de produit
                .FirstOrDefaultAsync(p => p.IdProduct == id);
            return result == null ? NotFound() :  _mapper.Map<ProductDetailDTO>(result);
        }
        
        // GET: api/Produits/id/{id}
        /// <summary>
        /// Retrieves a specific product by its name.
        /// </summary>
        /// <param name="name">The name of the product to retrieve.</param>
        /// <returns>An HTTP response containing the product corresponding to the name.</returns>
        /// <response code="200">The product was found and is returned.</response>
        /// <response code="404">No product was found with the specified name.</response>
        /// <response code="500">An internal server error occurred.</response>
        [HttpGet("name/{name}")]
        [ProducesResponseType(typeof(ProductDetailDTO),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ProductDetailDTO>> GetByName(string name)
        {
            var result = await _productManager.GetByStringAsync(name);

            if (result.Value == null)
            {
                return NotFound();
            }
            return _mapper.Map<ProductDetailDTO>(result.Value);
        }

        // PUT: api/Product/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        /// <summary>
        /// Modifie un produit existant grâce à son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du produit a recuperer</param>
        /// <returns>Une reponse HTTP contenant le resultat de l'opération.</returns>
        /// <response code="204">Le produit a ete trouve et a ete modifie.</response>
        /// <response code="400">Les donnees fournies sont invalides ou l'identifiant ne correspond pas à celui du produit.</response>
        /// <response code="404">Aucun produit n'a ete trouve avec l'identifiant specifie.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PutProduct(int id, ProductDto productDto)
        {
            if (id != productDto.IdProduct)
            {
                return BadRequest();
            }

            ActionResult<Product?> prodToUpdate = await _productManager.GetByIdAsync(id);

            if (prodToUpdate.Value == null)
            {
                return NotFound();
            }
            
            await _productManager.UpdateAsync(prodToUpdate.Value, _mapper.Map<Product>(productDto));
            return NoContent();
        }

        // POST: api/Product
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        /// <summary>
        /// Ajoute un nouveau produit à la base de donnees.
        /// </summary>
        /// <param name="productDto">Les donnees du produit on ete ajouter.</param>
        /// <returns>Une reponse HTTP contenant le produit cree.</returns>
        /// <response code="201">Le produit a ete cree avec succes.</response>
        /// <response code="400">Les donnees fournies sont invalides ou incompletes.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDto>> AddProduct(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            Product product = _mapper.Map<Product>(productDto);

            if (!string.IsNullOrWhiteSpace(productDto.TypeProduct))
            {
                var existingTypeProduct = await _context.TypeProducts
                    .FirstOrDefaultAsync(tp => tp.Name.ToLower() == productDto.TypeProduct.ToLower());
                
                if (existingTypeProduct != null)
                {
                    product.TypeProductNavigation = existingTypeProduct;
                }
                else
                {
                    TypeProduct typeProduct = new TypeProduct()
                    {
                        Name = productDto.TypeProduct
                    };
                    await _context.TypeProducts.AddAsync(typeProduct);
                    await _context.SaveChangesAsync();
                    product.TypeProductNavigation = typeProduct;
                }
            }

            if (!string.IsNullOrWhiteSpace(productDto.Brand))
            {
                var existingBrand = await _context.Brands
                    .FirstOrDefaultAsync(b => b.Name == productDto.Brand);
                
                if (existingBrand != null)
                {
                    product.BrandNavigation = existingBrand;
                }
                else
                {
                    Brand brand = new Brand()
                    {
                        Name = productDto.Brand
                    };
                    await _context.Brands.AddAsync(brand);
                    await _context.SaveChangesAsync();
                    product.BrandNavigation = brand;
                }
                
            }
            
            await _productManager.AddAsync(product);
            return CreatedAtAction("GetById", new { id = product.IdProduct }, productDto);
        }

        // DELETE: api/Product/5
        /// <summary>
        /// Supprime un produit existant par son identifiant.
        /// </summary>
        /// <param name="id">L'identifiant du produit a supprimer.</param>
        /// <returns>Une reponse HTTP indiquant le resultat de l'operation.</returns>
        /// <response code="204">Le produit a ete supprime avec succes.</response>
        /// <response code="404">Aucun produit n'a ete trouve avec l'identifiant specifie.</response>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            ActionResult<Product?> prodToDelete = await _productManager.GetByIdAsync(id);

            if (prodToDelete.Value == null)
            {
                return NotFound();
            }
            await _productManager.DeleteAsync(prodToDelete.Value);
            return NoContent();
        }
    }
}
