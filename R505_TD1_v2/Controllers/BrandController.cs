using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandController : Controller
{
    private readonly IDataRepository<Brand> _brandManager;
    private readonly IMapper _mapper;

    public BrandController(IDataRepository<Brand> manager, IMapper mapper)
    {
        _brandManager = manager;
        _mapper = mapper;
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
    public async Task<ActionResult<IEnumerable<BrandDTO?>>> GetAll()
    {
        IEnumerable<BrandDTO> actionResult = _mapper.Map<IEnumerable<BrandDTO>>(await _brandManager.GetAllAsync());
        return new ActionResult<IEnumerable<BrandDTO?>>(actionResult);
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
    public async Task<ActionResult<BrandDetailDTO>> GetById(int id)
    {
        ActionResult<Brand?> result = await _brandManager.GetByIdAsync(id);
        return result.Value != null ? _mapper.Map<BrandDetailDTO>(result.Value) : NotFound();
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
    public async Task<ActionResult<BrandDetailDTO>> GetByName(string name)
    {
        var result = await _brandManager.GetByStringAsync(name);
        if (result.Value == null)
        {
            return NotFound();
        } 
        return _mapper.Map<BrandDetailDTO>(result.Value);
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
    public async Task<IActionResult> PutBrand(int id, BrandDTO brandDto)
    {
        if (id != brandDto.IdBrand)
        {
            return BadRequest();
        }

        ActionResult<Brand?> brandToUpdate = await _brandManager.GetByIdAsync(id);

        if (brandToUpdate.Value == null)
        {
            return NotFound();
        }
        
        await _brandManager.UpdateAsync(brandToUpdate.Value, _mapper.Map<Brand>(brandDto));
        return NoContent();
    }

    // POST: api/Product
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    /// <summary>
    /// Ajoute un nouveau produit à la base de donnees.
    /// </summary>
    /// <param name="brandDto">Les donnees du produit on ete ajouter.</param>
    /// <returns>Une reponse HTTP contenant le produit cree.</returns>
    /// <response code="201">Le produit a ete cree avec succes.</response>
    /// <response code="400">Les donnees fournies sont invalides ou incompletes.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BrandDTO>> AddBrand(BrandDTO brandDto)
    {
        Brand brand = _mapper.Map<Brand>(brandDto);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        await _brandManager.AddAsync(brand);
        var result = _mapper.Map<BrandDTO>(brand);
        return CreatedAtAction("GetById", new { id = brand.IdBrand }, result);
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
    public async Task<IActionResult> DeleteBrand(int id)
    {
        ActionResult<Brand?> prodToDelete = await _brandManager.GetByIdAsync(id);

        if (prodToDelete.Value == null)
        {
            return NotFound();
        }
        await _brandManager.DeleteAsync(prodToDelete.Value);
        return NoContent();
    }
}