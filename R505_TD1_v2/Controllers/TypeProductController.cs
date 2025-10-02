using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TypeProductController : Controller
{
    private readonly IDataRepository<TypeProduct> _typeProductManager;
    private readonly IMapper _mapper;

    public TypeProductController(IDataRepository<TypeProduct> manager, IMapper mapper)
    {
        _typeProductManager = manager;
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
    public async Task<ActionResult<IEnumerable<TypeProductDto?>>> GetAll()
    {
        IEnumerable<TypeProductDto> actionResult = _mapper.Map<IEnumerable<TypeProductDto>>(await _typeProductManager.GetAllAsync());
        return new ActionResult<IEnumerable<TypeProductDto?>>(actionResult);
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
    public async Task<ActionResult<TypeProductDetailDto>> GetById(int id)
    {
        ActionResult<TypeProduct> result = await _typeProductManager.GetByIdAsync(id);
        if (result.Value == null)
        {
            return NotFound();
        } 
        return _mapper.Map<TypeProductDetailDto>(result.Value);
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
    [ProducesResponseType(typeof(TypeProduct),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TypeProductDetailDto>> GetByName(string name)
    {
        ActionResult<TypeProduct> result = await _typeProductManager.GetByStringAsync(name);
        if (result.Value == null)
        {
            return NotFound();
        } 
        return _mapper.Map<TypeProductDetailDto>(result.Value);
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
    public async Task<IActionResult> PutTypeProduct(int id, TypeProductDto typeProductDto)
    {
        if (id != typeProductDto.IdTypeProduct)
        {
            return BadRequest();
        }

        ActionResult<TypeProduct?> bdToUpdate = await _typeProductManager.GetByIdAsync(id);

        if (bdToUpdate.Value == null)
        {
            return NotFound();
        }
        
        await _typeProductManager.UpdateAsync(bdToUpdate.Value, _mapper.Map<TypeProduct>(typeProductDto));
        return NoContent();
    }

    // POST: api/Product
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    /// <summary>
    /// Ajoute un nouveau produit à la base de donnees.
    /// </summary>
    /// <param name="typeproduit">Les donnees du produit on ete ajouter.</param>
    /// <returns>Une reponse HTTP contenant le produit cree.</returns>
    /// <response code="201">Le produit a ete cree avec succes.</response>
    /// <response code="400">Les donnees fournies sont invalides ou incompletes.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TypeProductDto>> AddTypeProduct(TypeProductDto typeProductDto)
    {
        TypeProduct typeProduct = _mapper.Map<TypeProduct>(typeProductDto);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        await _typeProductManager.AddAsync(typeProduct);
        var result = _mapper.Map<TypeProductDto>(typeProduct);
        return CreatedAtAction("GetBrand", new { id = typeProduct.IdTypeProduct }, result);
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
    public async Task<IActionResult> DeleteTypeProduct(int id)
    {
        ActionResult<TypeProduct?> prodToDelete = await _typeProductManager.GetByIdAsync(id);

        if (prodToDelete.Value == null)
        {
            return NotFound();
        }
        await _typeProductManager.DeleteAsync(prodToDelete.Value);
        return NoContent();
    }
}