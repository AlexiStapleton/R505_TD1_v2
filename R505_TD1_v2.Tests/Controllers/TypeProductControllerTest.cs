using System;
using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using R505_TD1_v2.Controllers;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Mapper;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.EntityFramework;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Tests.Controllers;

[TestClass]
[TestSubject(typeof(TypeProductController))]
[TestCategory("integration")]
public class TypeProductControllerTest
{

    private ProductsdbContext _context;
    private TypeProductController _typeProductController;
    private IMapper _mapper;
    
    private TypeProduct _defaultTypeProduct1;
    private TypeProduct _defaultTypeProduct2;

    [TestInitialize]
    public void Init()
    {
        var builder = new DbContextOptionsBuilder<ProductsdbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString());
        _context = new ProductsdbContext(builder.Options);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        
        _mapper = config.CreateMapper();
        
        //CleanupDatabase();

        InitializeDefaultBrands();
        
        var manager = new TypeProductManager(_context);
        _typeProductController = new TypeProductController(manager, _mapper);
    }
    
    private void InitializeDefaultBrands()
    {
        _defaultTypeProduct1 = new TypeProduct()
        {
            Name = "Ordinateur"
        };

        _defaultTypeProduct2 = new TypeProduct()
        {
            Name = "Tablette",
        };
    }
    
    [TestMethod]
    public void ShouldGetTypeProductById()
    {
        //given
        _context.TypeProducts.Add(_defaultTypeProduct1);
        _context.SaveChanges();
        
        //When
        ActionResult<TypeProductDetailDto> action = _typeProductController.GetById(_defaultTypeProduct1.IdTypeProduct).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(TypeProductDetailDto));
        
        Assert.AreEqual(_defaultTypeProduct1.Name, action.Value.Name);
    }

    [TestMethod]
    public void GetTypeProductShouldReturnNotFound()
    {
        //Given
        int noneId = 0;
        
        //When
        ActionResult<TypeProductDetailDto> action = _typeProductController.GetById(noneId).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le brand est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
    }

    [TestMethod]
    public void ShouldGetAllTypeProducts()
    {
        //Given
        _context.TypeProducts.AddRange(new[] {_defaultTypeProduct1, _defaultTypeProduct2});
        _context.SaveChanges();
        
        //When
        ActionResult<IEnumerable<TypeProductDto>> typeProducts = _typeProductController.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(typeProducts);
        Assert.IsInstanceOfType(typeProducts.Value, typeof(IEnumerable<TypeProductDto>));

        IEnumerable<TypeProductDto> typeProductsList = typeProducts.Value.ToList();
        Assert.IsTrue(typeProductsList.Count() == 2, "There should be 2 TypeProducts");
    }

    [TestMethod]
    public void ShouldGetTypeProductByName()
    {
        //Given
        _context.TypeProducts.Add(_defaultTypeProduct1);
        _context.SaveChanges();
        
        //When
        ActionResult<TypeProductDetailDto> action = _typeProductController.GetByName(_defaultTypeProduct1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(TypeProductDetailDto));
        Assert.AreEqual(_defaultTypeProduct1.Name, action.Value.Name);
    }

    [TestMethod]
    public void ShouldNotGetTypeProductByName()
    {
        //Given
        string noneName = "";
        
        //When
        ActionResult<TypeProductDetailDto> action = _typeProductController.GetByName(noneName).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
    }

    [TestMethod]
    public void ShouldAddTypeProduct()
    {
        //Given
        TypeProductDto brandToAdd = _mapper.Map<TypeProductDto>(_defaultTypeProduct1); 
        //When
        ActionResult<TypeProductDto> action = _typeProductController.AddTypeProduct(brandToAdd).GetAwaiter().GetResult();
        var createdResult = action.Result as CreatedAtActionResult;
        var typeproduct = createdResult.Value as TypeProductDto;
        //Then
        TypeProduct brandInDb = _context.TypeProducts.Find(typeproduct.IdTypeProduct);
        
        Assert.IsNotNull(brandInDb);
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
    }

    [TestMethod]
    public void ShouldUpdateTypeProduct()
    {
        //Given
        _context.TypeProducts.Add(_defaultTypeProduct1);
        _context.SaveChanges();
        TypeProductDto brandToUpdate = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        brandToUpdate.Name = "newName";
        
        //When
        IActionResult action = _typeProductController.PutTypeProduct(_defaultTypeProduct1.IdTypeProduct, brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        TypeProduct editedTypeProduct = _context.TypeProducts.Find(_defaultTypeProduct1.IdTypeProduct);
        Assert.IsNotNull(editedTypeProduct);
        Assert.AreEqual(brandToUpdate.Name, editedTypeProduct.Name);
    }

    [TestMethod]
    public void ShouldNotUpdateTypeProductBecauseNoId()
    {
        //Given
        _context.TypeProducts.Add(_defaultTypeProduct1);
        _context.SaveChanges();
        TypeProductDto brandToUpdate = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        brandToUpdate.Name = "newName";
        
        //When
        IActionResult action = _typeProductController.PutTypeProduct(0 , brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
    }

    [TestMethod]
    public void ShouldNotUpdateTypeProductBecauseNoTypeProduct()
    {
        // Given : Un produit qui n'existe pas en base
        int nonExistentId = 0;
        TypeProductDto brandToUpdate = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _typeProductController.PutTypeProduct(nonExistentId, brandToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
    }

    [TestMethod]
    public void ShouldDeleteTypeProduct()
    {
        _context.TypeProducts.Add(_defaultTypeProduct1);
        _context.SaveChanges();
        
        IActionResult  action = _typeProductController.DeleteTypeProduct(_defaultTypeProduct1.IdTypeProduct).GetAwaiter().GetResult();
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        Assert.IsNull(_context.TypeProducts.Find(_defaultTypeProduct1.IdTypeProduct));
    }

    [TestMethod]
    public void ShouldNotDeleteTypeProductBecauseNoId()
    {
        // Given : 
        int nonExistentId = 99999;
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _typeProductController.DeleteTypeProduct(nonExistentId).GetAwaiter().GetResult();
        
        // Then : Test sur le type de action.result (NotFound)
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
}