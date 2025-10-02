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
[TestSubject(typeof(BrandController))]
[TestCategory("integration")]
public class BrandControllerTest
{

    private ProductsdbContext _context;
    private BrandController _brandController;
    private IMapper _mapper;
    
    private Brand _defaultBrand1;
    private Brand _defaultBrand2;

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
        
        var manager = new BrandManager(_context);
        _brandController = new BrandController(manager, _mapper);
    }
    
    private void InitializeDefaultBrands()
    {
        _defaultBrand1 = new Brand()
        {
            Name = "Apple"
        };

        _defaultBrand2 = new Brand()
        {
            Name = "Samsung",
        };
    }
    
    [TestMethod]
    public void ShouldGetBrandById()
    {
        //given
        _context.Brands.Add(_defaultBrand1);
        _context.SaveChanges();
        
        //When
        ActionResult<BrandDetailDTO> action = _brandController.GetById(_defaultBrand1.IdBrand).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(BrandDetailDTO));
        
        Assert.AreEqual(_defaultBrand1.Name, action.Value.Name);
    }

    [TestMethod]
    public void GetBrandShouldReturnNotFound()
    {
        //Given
        int noneId = 0;
        
        //When
        ActionResult<BrandDetailDTO> action = _brandController.GetById(noneId).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le brand est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
    }

    [TestMethod]
    public void ShouldGetAllBrands()
    {
        //Given
        _context.Brands.AddRange(new[] {_defaultBrand1, _defaultBrand2});
        _context.SaveChanges();
        
        //When
        ActionResult<IEnumerable<BrandDTO>> brands = _brandController.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(brands);
        Assert.IsInstanceOfType(brands.Value, typeof(IEnumerable<BrandDTO>));

        IEnumerable<BrandDTO> BrandList = brands.Value.ToList();
        Assert.IsTrue(BrandList.Count() == 2, "There should be 2 Brands");
    }

    [TestMethod]
    public void ShouldGetBrandByName()
    {
        //Given
        _context.Brands.Add(_defaultBrand1);
        _context.SaveChanges();
        
        //When
        ActionResult<BrandDetailDTO> action = _brandController.GetByName(_defaultBrand1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(BrandDetailDTO));
        Assert.AreEqual(_defaultBrand1.Name, action.Value.Name);
    }

    [TestMethod]
    public void ShouldNotGetBrandByName()
    {
        //Given
        string noneName = "";
        
        //When
        ActionResult<BrandDetailDTO> action = _brandController.GetByName(noneName).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
    }

    [TestMethod]
    public void ShouldAddBrand()
    {
        //Given
        BrandDTO brandToAdd = _mapper.Map<BrandDTO>(_defaultBrand1); 
        //When
        ActionResult<BrandDTO> action = _brandController.AddBrand(brandToAdd).GetAwaiter().GetResult();
        var createdResult = action.Result as CreatedAtActionResult;
        var brand = createdResult.Value as BrandDTO;
        //Then
        Brand brandInDb = _context.Brands.Find(brand.IdBrand);
        
        Assert.IsNotNull(brandInDb);
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
    }

    [TestMethod]
    public void ShouldUpdateBrand()
    {
        //Given
        _context.Brands.Add(_defaultBrand1);
        _context.SaveChanges();
        BrandDTO brandToUpdate = _mapper.Map<BrandDTO>(_defaultBrand1);
        brandToUpdate.Name = "newName";
        
        //When
        IActionResult action = _brandController.PutBrand(_defaultBrand1.IdBrand, brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        Brand editedBrand = _context.Brands.Find(_defaultBrand1.IdBrand);
        Assert.IsNotNull(editedBrand);
        Assert.AreEqual(brandToUpdate.Name, editedBrand.Name);
    }

    [TestMethod]
    public void ShouldNotUpdateBrandBecauseNoId()
    {
        //Given
        _context.Brands.Add(_defaultBrand1);
        _context.SaveChanges();
        BrandDTO brandToUpdate = _mapper.Map<BrandDTO>(_defaultBrand1);
        brandToUpdate.Name = "newName";
        
        //When
        IActionResult action = _brandController.PutBrand(0 , brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
    }

    [TestMethod]
    public void ShouldNotUpdateBrandBecauseNoBrand()
    {
        // Given : Un produit qui n'existe pas en base
        int nonExistentId = 0;
        BrandDTO brandToUpdate = _mapper.Map<BrandDTO>(_defaultBrand1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _brandController.PutBrand(nonExistentId, brandToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
    }

    [TestMethod]
    public void ShouldDeleteBrand()
    {
        _context.Brands.Add(_defaultBrand1);
        _context.SaveChanges();
        
        IActionResult  action = _brandController.DeleteBrand(_defaultBrand1.IdBrand).GetAwaiter().GetResult();
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        Assert.IsNull(_context.Brands.Find(_defaultBrand1.IdBrand));
    }

    [TestMethod]
    public void ShouldNotDeleteBrandBecauseNoId()
    {
        // Given : 
        int nonExistentId = 99999;
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _brandController.DeleteBrand(nonExistentId).GetAwaiter().GetResult();
        
        // Then : Test sur le type de action.result (NotFound)
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
}