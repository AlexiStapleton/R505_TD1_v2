using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using R505_TD1_v2.Controllers;
using Moq;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using R505_TD1_v2.DTO;
using R505_TD1_v2.Mapper;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.EntityFramework;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Tests.Controllers;

[TestClass]
[TestSubject(typeof(ProductController))]
[TestCategory("mock")]
public class ProductControllerMockTest
{
    private Mock<IDataRepository<Product>> _manager;
    private IMapper _mapper;
    private ProductController _controller;
    private ProductsdbContext _context;
    
    private Product _defaultProduct1;
    private Product _defaultProduct2;
    private IEnumerable<Product> _productsInDb;

    [TestInitialize]
    public void Init()
    {
        /*var builder = new DbContextOptionsBuilder<ProductsdbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        
        _context = new ProductsdbContext(builder);
        
        _context.Products.AddRange(_defaultProduct1, _defaultProduct2);
        _context.SaveChanges();*/

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });

        _mapper = config.CreateMapper();
        
        InitializeDefaultProducts();

        _manager = new Mock<IDataRepository<Product>>();
        
        //Given
        
        _controller = new ProductController(_mapper, _manager.Object, _context);
    }
    
    private void InitializeDefaultProducts()
    {
        _defaultProduct1 = new Product()
        {
            Name = "Chaise par défaut",
            DescriptionProduct = "Une chaise de test",
            NamePhoto = "chaise-test.jpg",
            UriPhoto = "https://example.com/chaise-test.jpg"
        };

        _defaultProduct2 = new Product()
        {
            Name = "Table par défaut",
            DescriptionProduct = "Une table de test",
            NamePhoto = "table-test.jpg",
            UriPhoto = "https://example.com/table-test.jpg"
        };

        _productsInDb =
        [
            _defaultProduct1,
            _defaultProduct2
        ];
    }
    
    [TestMethod]
    public void ShouldGetProductByIdMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct))
            .ReturnsAsync(_defaultProduct1);
        //When
        ActionResult<ProductDetailDTO> action = _controller.GetById(_defaultProduct1.IdProduct).GetAwaiter().GetResult();
        
        //Then
        _manager.Verify(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(ProductDetailDTO));
        ProductDetailDTO returnProduct = action.Value;
        Assert.AreEqual(_defaultProduct1, _mapper.Map<Product>(returnProduct));
    }

    [TestMethod]
    public void GetProductShouldReturnNotFoundMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(999))
            .ReturnsAsync(new ActionResult<Product>(new NotFoundResult()));
        
        //When
        ActionResult<ProductDetailDTO> action = _controller.GetById(999).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le produit est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
        _manager.Verify(manager => manager.GetByIdAsync(999), Times.Once);
    }

    [TestMethod]
    public void ShouldGetAllProductsMock()
    {
        //Given
        
        _manager
            .Setup(manager => manager.GetAllAsync())
            .ReturnsAsync(new List<Product>(_productsInDb));
        
        
        //When
        ActionResult<IEnumerable<ProductDto>> products = _controller.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(products);
        Assert.IsInstanceOfType(products.Value, typeof(IEnumerable<ProductDto>));

        IEnumerable<ProductDto> productList = products.Value.ToList();
        Assert.IsTrue(
            _mapper.Map<IEnumerable<ProductDto>>(_productsInDb).SequenceEqual(products.Value)
            );
        
        _manager.Verify(manager => manager.GetAllAsync(), Times.Once);
    }

    [TestMethod]
    public void ShouldGetProductByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync(_defaultProduct1.Name))
            .ReturnsAsync(_defaultProduct1);
        
        //When
        ActionResult<ProductDetailDTO> action = _controller.GetByName(_defaultProduct1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(ProductDetailDTO));
        Assert.AreEqual(_defaultProduct1.Name, action.Value.Name);
        _manager.Verify(manager => manager.GetByStringAsync(_defaultProduct1.Name), Times.Once);
    }

    [TestMethod]
    public void ShouldNotGetProductByNameMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByStringAsync("notExistingName"))
            .ReturnsAsync(new ActionResult<Product>(new NotFoundResult()));
        
        //When
        ActionResult<ProductDetailDTO> action = _controller.GetByName("notExistingName").GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
        _manager.Verify(manager => manager.GetByStringAsync("notExistingName"), Times.Once);
    }

    [TestMethod]
    public void ShouldAddProductMock()
    {
        //Given
        ProductDetailDTO product = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        _manager
            .Setup(manager => manager.AddAsync(_defaultProduct1));
            
        //When
        ActionResult<ProductDetailDTO> action = _controller.AddProduct(product).GetAwaiter().GetResult();
        //Then
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
        
        _manager.Verify(manager => manager.AddAsync(_defaultProduct1), Times.Once);
    }

    [TestMethod]
    public void ShouldUpdateProductMock()
    {
        //Given
        Product productToUpdate = _defaultProduct1;
        productToUpdate.Name = "newName";
        productToUpdate.DescriptionProduct = "newDescription";
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct))
            .ReturnsAsync(_defaultProduct1);
        
        _manager
            .Setup(manager => manager.UpdateAsync(_defaultProduct1, productToUpdate));
        //When
        IActionResult action = _controller.PutProduct(_defaultProduct1.IdProduct, _mapper.Map<ProductDetailDTO>(productToUpdate)).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(_defaultProduct1, productToUpdate), Times.Once);
    }

    [TestMethod]
    public void ShouldNotUpdateProductBecauseNoIdMock()
    {
        //Given
        ProductDetailDTO productToUpdate = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        
        //When
        IActionResult action = _controller.PutProduct(0 , productToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
        
        _manager.Verify(manager => manager.GetByIdAsync(0), Times.Never);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<Product>(), It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public void ShouldNotUpdateProductBecauseNoProductMock()
    {
        // Given : Un produit qui n'existe pas en base
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct))
            .ReturnsAsync((Product)null);
        
        ProductDetailDTO productToUpdate = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _controller.PutProduct(_defaultProduct1.IdProduct, productToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
        _manager.Verify(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct), Times.Once);
        _manager.Verify(manager => manager.UpdateAsync(It.IsAny<Product>(), It.IsAny<Product>()), Times.Never);
    }

    [TestMethod]
    public void ShouldDeleteProductMock()
    {
        //Given
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct))
            .ReturnsAsync(_defaultProduct1);
        
        _manager
            .Setup(manager => manager.DeleteAsync(_defaultProduct1));
        
        //When
        IActionResult  action = _controller.DeleteProduct(_defaultProduct1.IdProduct).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        _manager.Verify(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct), Times.Once);
        _manager.Verify(manager => manager.DeleteAsync(_defaultProduct1), Times.Once);
    }

    [TestMethod]
    public void ShouldNotDeleteProductBecauseNoIdMock()
    {
        // Given : 
        
        _manager
            .Setup(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct))
            .ReturnsAsync((Product)null);
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _controller.DeleteProduct(_defaultProduct1.IdProduct).GetAwaiter().GetResult();
        
        // Then: Test sur le type de action.result (NotFound)
        _manager.Verify(manager => manager.GetByIdAsync(_defaultProduct1.IdProduct), Times.Once);
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
}