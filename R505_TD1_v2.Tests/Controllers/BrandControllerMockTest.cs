using System.Collections.Generic;
using System.Linq;
using AutoMapper;
using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using R505_TD1_v2.Controllers;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Mapper;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Tests.Controllers;

[TestClass]
[TestSubject(typeof(BrandController))]
[TestCategory("mock")]
public class BrandControllerMockTest
{
    private Mock<BrandManager> _manager;
    private IMapper _mapper;
    private BrandController _controller;
    
    private Brand _defaultBrand1;
    private Brand _defaultBrand2;
    private IEnumerable<Brand> _brandsInDb;

    [TestInitialize]
    public void Init()
    {

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });

        _mapper = config.CreateMapper();
        
        InitializeDefaultBrands();

        _manager = new Mock<BrandManager>();
        
        //Given
        
        _controller = new BrandController(_manager.Object, _mapper);
    }
    
    private void InitializeDefaultBrands()
    {
        _defaultBrand1 = new Brand()
        {
            Name = "Chaise par défaut",
        };

        _defaultBrand2 = new Brand()
        {
            Name = "Table par défaut",
        };

        _brandsInDb =
        [
            _defaultBrand1,
            _defaultBrand2
        ];
    }
    
    [TestMethod]
    public void ShouldGetBrandByIdMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand))
            .ReturnsAsync(_defaultBrand1);
        //When
        ActionResult<BrandDetailDTO> action = _controller.GetById(_defaultBrand1.IdBrand).GetAwaiter().GetResult();
        
        //Then
        _manager.Verify(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(BrandDetailDTO));
        BrandDetailDTO returnBrand = action.Value;
        Assert.AreEqual(_defaultBrand1, _mapper.Map<Brand>(returnBrand));
    }

    [TestMethod]
    public void GetBrandShouldReturnNotFoundMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(999))
            .ReturnsAsync(new ActionResult<Brand>(new NotFoundResult()));
        
        //When
        ActionResult<BrandDetailDTO> action = _controller.GetById(999).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le produit est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
        _manager.Verify(manager => manager.GetByIdAsync(999), Times.Once);
    }

    [TestMethod]
    public void ShouldGetAllBrandsMock()
    {
        //Given
        
        _manager
            .Setup(manager => manager.GetAllAsync())
            .ReturnsAsync(new List<Brand>(_brandsInDb));
        
        
        //When
        ActionResult<IEnumerable<BrandDTO>> brands = _controller.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(brands);
        Assert.IsInstanceOfType(brands.Value, typeof(IEnumerable<BrandDTO>));

        IEnumerable<BrandDTO> brandList = brands.Value.ToList();
        Assert.IsTrue(brandList.Count() >= _brandsInDb.Count(), "There should be 2 brands");
        
        _manager.Verify(manager => manager.GetAllAsync(), Times.Once);
    }

    [TestMethod]
    public void ShouldGetBrandByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync(_defaultBrand1.Name))
            .ReturnsAsync(_defaultBrand1);
        
        //When
        ActionResult<BrandDetailDTO> action = _controller.GetByName(_defaultBrand1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(BrandDetailDTO));
        Assert.AreEqual(_defaultBrand1.Name, action.Value.Name);
        _manager.Verify(manager => manager.GetByStringAsync(_defaultBrand1.Name), Times.Once);
    }

    [TestMethod]
    public void ShouldNotGetBrandByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync("notExistingName"))
            .ReturnsAsync(new ActionResult<Brand>(new NotFoundResult()));
        
        //When
        ActionResult<BrandDetailDTO> action = _controller.GetByName("notExistingName").GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
        _manager.Verify(manager => manager.GetByStringAsync("notExistingName"), Times.Once);
    }

    [TestMethod]
    public void ShouldAddBrandMock()
    {
        //Given
        BrandDTO brand = _mapper.Map<BrandDTO>(_defaultBrand1);
        _manager
            .Setup(manager => manager.AddAsync(_defaultBrand1));
            
        //When
        ActionResult<BrandDTO> action = _controller.AddBrand(brand).GetAwaiter().GetResult();
        //Then
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
        
        _manager.Verify(manager => manager.AddAsync(_defaultBrand1), Times.Once);
    }

    [TestMethod]
    public void ShouldUpdateBrandMock()
    {
        //Given
        Brand brandToUpdate = _defaultBrand1;
        brandToUpdate.Name = "newName";
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand))
            .ReturnsAsync(_defaultBrand1);
        
        _manager
            .Setup(manager => manager.UpdateAsync(_defaultBrand1, brandToUpdate));
        //When
        IActionResult action = _controller.PutBrand(_defaultBrand1.IdBrand, _mapper.Map<BrandDTO>(brandToUpdate)).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(_defaultBrand1, brandToUpdate), Times.Once);
    }

    [TestMethod]
    public void ShouldNotUpdateBrandBecauseNoIdMock()
    {
        //Given
        BrandDTO brandToUpdate = _mapper.Map<BrandDTO>(_defaultBrand1);
        
        //When
        IActionResult action = _controller.PutBrand(0 , brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
        
        _manager.Verify(manager => manager.GetByIdAsync(0), Times.Never);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<Brand>(), It.IsAny<Brand>()), Times.Never);
    }

    [TestMethod]
    public void ShouldNotUpdateBrandBecauseNoBrandMock()
    {
        // Given : Un produit qui n'existe pas en base
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand))
            .ReturnsAsync((Brand)null);
        
        BrandDTO brandToUpdate = _mapper.Map<BrandDTO>(_defaultBrand1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _controller.PutBrand(_defaultBrand1.IdBrand, brandToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<Brand>(), It.IsAny<Brand>()), Times.Never);
    }

    [TestMethod]
    public void ShouldDeleteBrandMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand))
            .ReturnsAsync(_defaultBrand1);
        
        _manager
            .Setup(manager => manager.DeleteAsync(_defaultBrand1));
        
        //When
        IActionResult  action = _controller.DeleteBrand(_defaultBrand1.IdBrand).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        _manager.Verify(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand), Times.Once);
        _manager.Verify(manager => manager.DeleteAsync(_defaultBrand1), Times.Once);
    }

    [TestMethod]
    public void ShouldNotDeleteBrandBecauseNoIdMock()
    {
        // Given : 
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand))
            .ReturnsAsync((Brand)null);
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _controller.DeleteBrand(_defaultBrand1.IdBrand).GetAwaiter().GetResult();
        
        // Then : Test sur le type de action.result (NotFound)
        _manager.Verify(manager => manager.GetByIdAsync(_defaultBrand1.IdBrand), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
}