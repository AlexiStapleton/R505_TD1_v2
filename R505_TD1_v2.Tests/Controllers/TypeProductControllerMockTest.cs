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
[TestSubject(typeof(TypeProductController))]
[TestCategory("mock")]
public class TypeProductControllerMockTest
{
    private Mock<IDataRepository<TypeProduct>> _manager;
    private IMapper _mapper;
    private TypeProductController _controller;
    
    private TypeProduct _defaultTypeProduct1;
    private TypeProduct _defaultTypeProduct2;
    private IEnumerable<TypeProduct> _brandsInDb;

    public TypeProductControllerMockTest()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        IMapper mapperInstance = config.CreateMapper();
        _manager = new Mock<IDataRepository<TypeProduct>>();
        _mapper = mapperInstance;
        _controller = new TypeProductController(_manager.Object, _mapper);
    }
    
    [TestInitialize]
    public void InitializeDefaultTypeProducts()
    {
        _defaultTypeProduct1 = new TypeProduct()
        {
            Name = "Chaise par défaut",
        };

        _defaultTypeProduct2 = new TypeProduct()
        {
            Name = "Table par défaut",
        };

        _brandsInDb =
        [
            _defaultTypeProduct1,
            _defaultTypeProduct2
        ];
    }
    
    [TestMethod]
    public void ShouldGetTypeProductByIdMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct))
            .ReturnsAsync(_defaultTypeProduct1);
        //When
        ActionResult<TypeProductDetailDto> action = _controller.GetById(_defaultTypeProduct1.IdTypeProduct).GetAwaiter().GetResult();
        
        //Then
        _manager.Verify(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(TypeProductDetailDto));
        TypeProductDetailDto returnTypeProduct = action.Value;
        Assert.AreEqual(_defaultTypeProduct1, _mapper.Map<TypeProduct>(returnTypeProduct));
    }

    [TestMethod]
    public void GetTypeProductShouldReturnNotFoundMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(999))
            .ReturnsAsync(new ActionResult<TypeProduct>(new NotFoundResult()));
        
        //When
        ActionResult<TypeProductDetailDto> action = _controller.GetById(999).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le produit est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
        _manager.Verify(manager => manager.GetByIdAsync(999), Times.Once);
    }

    [TestMethod]
    public void ShouldGetAllTypeProductsMock()
    {
        //Given
        
        _manager
            .Setup(manager => manager.GetAllAsync())
            .ReturnsAsync(new List<TypeProduct>(_brandsInDb));
        
        
        //When
        ActionResult<IEnumerable<TypeProductDto>> brands = _controller.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(brands);
        Assert.IsInstanceOfType(brands.Value, typeof(IEnumerable<TypeProductDto>));

        IEnumerable<TypeProductDto> brandList = brands.Value.ToList();
        Assert.IsTrue(brandList.Count() >= _brandsInDb.Count(), "There should be 2 brands");
        
        _manager.Verify(manager => manager.GetAllAsync(), Times.Once);
    }

    [TestMethod]
    public void ShouldGetTypeProductByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync(_defaultTypeProduct1.Name))
            .ReturnsAsync(_defaultTypeProduct1);
        
        //When
        ActionResult<TypeProductDetailDto> action = _controller.GetByName(_defaultTypeProduct1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(TypeProductDetailDto));
        Assert.AreEqual(_defaultTypeProduct1.Name, action.Value.Name);
        _manager.Verify(manager => manager.GetByStringAsync(_defaultTypeProduct1.Name), Times.Once);
    }

    [TestMethod]
    public void ShouldNotGetTypeProductByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync("notExistingName"))
            .ReturnsAsync(new ActionResult<TypeProduct>(new NotFoundResult()));
        
        //When
        ActionResult<TypeProductDetailDto> action = _controller.GetByName("notExistingName").GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
        _manager.Verify(manager => manager.GetByStringAsync("notExistingName"), Times.Once);
    }

    [TestMethod]
    public void ShouldAddTypeProductMock()
    {
        //Given
        TypeProductDto brand = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        _manager
            .Setup(manager => manager.AddAsync(_defaultTypeProduct1));
            
        //When
        ActionResult<TypeProductDto> action = _controller.AddTypeProduct(brand).GetAwaiter().GetResult();
        //Then
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
        
        _manager.Verify(manager => manager.AddAsync(_defaultTypeProduct1), Times.Once);
    }

    [TestMethod]
    public void ShouldUpdateTypeProductMock()
    {
        //Given
        TypeProduct brandToUpdate = _defaultTypeProduct1;
        brandToUpdate.Name = "newName";
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct))
            .ReturnsAsync(_defaultTypeProduct1);
        
        _manager
            .Setup(manager => manager.UpdateAsync(_defaultTypeProduct1, brandToUpdate));
        //When
        IActionResult action = _controller.PutTypeProduct(_defaultTypeProduct1.IdTypeProduct, _mapper.Map<TypeProductDto>(brandToUpdate)).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(_defaultTypeProduct1, brandToUpdate), Times.Once);
    }

    [TestMethod]
    public void ShouldNotUpdateTypeProductBecauseNoIdMock()
    {
        //Given
        TypeProductDto brandToUpdate = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        
        //When
        IActionResult action = _controller.PutTypeProduct(999 , brandToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
        
        _manager.Verify(manager => manager.GetByIdAsync(0), Times.Never);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<TypeProduct>(), It.IsAny<TypeProduct>()), Times.Never);
    }

    [TestMethod]
    public void ShouldNotUpdateTypeProductBecauseNoTypeProductMock()
    {
        // Given : Un produit qui n'existe pas en base
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct))
            .ReturnsAsync((TypeProduct)null);
        
        TypeProductDto brandToUpdate = _mapper.Map<TypeProductDto>(_defaultTypeProduct1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _controller.PutTypeProduct(_defaultTypeProduct1.IdTypeProduct, brandToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<TypeProduct>(), It.IsAny<TypeProduct>()), Times.Never);
    }

    [TestMethod]
    public void ShouldDeleteTypeProductMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct))
            .ReturnsAsync(_defaultTypeProduct1);
        
        _manager
            .Setup(manager => manager.DeleteAsync(_defaultTypeProduct1));
        
        //When
        IActionResult  action = _controller.DeleteTypeProduct(_defaultTypeProduct1.IdTypeProduct).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        _manager.Verify(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct), Times.Once);
        _manager.Verify(manager => manager.DeleteAsync(_defaultTypeProduct1), Times.Once);
    }

    [TestMethod]
    public void ShouldNotDeleteTypeProductBecauseNoIdMock()
    {
        // Given : 
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct))
            .ReturnsAsync((TypeProduct)null);
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _controller.DeleteTypeProduct(_defaultTypeProduct1.IdTypeProduct).GetAwaiter().GetResult();
        
        // Then : Test sur le type de action.result (NotFound)
        _manager.Verify(manager => manager.GetByIdAsync(_defaultTypeProduct1.IdTypeProduct), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
}