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
[TestSubject(typeof(ProductController))]
[TestCategory("integration")]
public class ProductControllerTest
{
    private ProductsdbContext _context;
    private ProductController _productController;
    private IMapper _mapper;
    
    private Product _defaultProduct1;
    private Product _defaultProduct2;

    [TestInitialize]
    public void Init()
    {
        var builder = new DbContextOptionsBuilder<ProductsdbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString());
            //.UseNpgsql("Server=localhost;Port=5432;Database=produitdb;Username=postgres;Password=postgres");
        _context = new ProductsdbContext(builder.Options);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        
        _mapper = config.CreateMapper();
        
        //CleanupDatabase();

        InitializeDefaultProducts();
        
        var manager = new CRUDManager<Product>(_context);
        _productController = new ProductController(_mapper, manager, _context);
        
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
    }
    
    [TestMethod]
    public void ShouldGetProductById()
    {
        //given
        _context.Products.Add(_defaultProduct1);
        _context.SaveChanges();
        
        //When
        ActionResult<ProductDetailDTO> action = _productController.GetById(_defaultProduct1.IdProduct).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(ProductDetailDTO));
        
        Assert.AreEqual(_defaultProduct1.Name, action.Value.Name);
    }

    [TestMethod]
    public void GetProductShouldReturnNotFound()
    {
        //Given
        int noneId = 0;
        
        //When
        ActionResult<ProductDetailDTO> action = _productController.GetById(noneId).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value, "Le produit est null");
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
       
    }

    [TestMethod]
    public void ShouldGetAllProducts()
    {
        //Given
        _context.Products.AddRange(new[] {_defaultProduct1, _defaultProduct2});
        _context.SaveChanges();
        
        //When
        ActionResult<IEnumerable<ProductDto>> products = _productController.GetAll().GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(products);
        Assert.IsInstanceOfType(products.Value, typeof(IEnumerable<ProductDto>));

        IEnumerable<ProductDto> productList = products.Value.ToList();
        Assert.IsTrue(productList.Count() >= 2, "There should be 2 products");
    }

    [TestMethod]
    public void ShouldGetProductByName()
    {
        //Given
        _context.Products.Add(_defaultProduct1);
        _context.SaveChanges();
        
        //When
        ActionResult<ProductDetailDTO> action = _productController.GetByName(_defaultProduct1.Name).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Value, typeof(ProductDetailDTO));
        Assert.AreEqual(_defaultProduct1.Name, action.Value.Name);
    }

    [TestMethod]
    public void ShouldNotGetProductByName()
    {
        //Given
        string noneName = "";
        
        //When
        ActionResult<ProductDetailDTO> action = _productController.GetByName(noneName).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNull(action.Value);
        Assert.IsInstanceOfType(action.Result, typeof(NotFoundResult), "Action was not found");
    }

    [TestMethod]
    public void ShouldAddProduct()
    {
        //Given
        ProductDetailDTO productToAdd = _mapper.Map<ProductDetailDTO>(_defaultProduct1); 
        //When
        ActionResult<ProductDetailDTO> action = _productController.AddProduct(productToAdd).GetAwaiter().GetResult();
        var createdResult = action.Result as CreatedAtActionResult;
        var product = createdResult.Value as ProductDetailDTO;
        //Then
        Product productInDb = _context.Products.Find(product.IdProduct);
        
        Assert.IsNotNull(productInDb);
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action.Result, typeof(CreatedAtActionResult));
    }

    [TestMethod]
    public void ShouldUpdateProduct()
    {
        //Given
        _context.Products.Add(_defaultProduct1);
        _context.SaveChanges();
        ProductDetailDTO productToUpdate = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        productToUpdate.Name = "newName";
        productToUpdate.TypeProduct = "newType";
        productToUpdate.Brand = "newBrand";
        
        //When
        IActionResult action = _productController.PutProduct(_defaultProduct1.IdProduct, productToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult), "Action was not ok");
        
        Product editedProduct = _context.Products.Find(_defaultProduct1.IdProduct);
        Assert.IsNotNull(editedProduct);
        Assert.AreEqual(productToUpdate.Name, editedProduct.Name);
    }

    [TestMethod]
    public void ShouldNotUpdateProductBecauseNoId()
    {
        //Given
        _context.Products.Add(_defaultProduct1);
        _context.SaveChanges();
        ProductDetailDTO productToUpdate = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        productToUpdate.Name = "newName";
        productToUpdate.Brand = "newBrand";
        
        //When
        IActionResult action = _productController.PutProduct(0 , productToUpdate).GetAwaiter().GetResult();
        
        //Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(BadRequestResult), "Bad request");
    }

    [TestMethod]
    public void ShouldNotUpdateProductBecauseNoProduct()
    {
        // Given : Un produit qui n'existe pas en base
        int nonExistentId = 0;
        ProductDetailDTO productToUpdate = _mapper.Map<ProductDetailDTO>(_defaultProduct1);
        // When : tentative de modification d'un produit qui n'existe pas
        IActionResult action = _productController.PutProduct(nonExistentId, productToUpdate).GetAwaiter().GetResult();
        
        // Then
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
        
    }

    [TestMethod]
    public void ShouldDeleteProduct()
    {
        _context.Products.Add(_defaultProduct1);
        _context.SaveChanges();
        
        IActionResult  action = _productController.DeleteProduct(_defaultProduct1.IdProduct).GetAwaiter().GetResult();
        
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NoContentResult));
        Assert.IsNull(_context.Products.Find(_defaultProduct1.IdProduct));
    }

    [TestMethod]
    public void ShouldNotDeleteProductBecauseNoId()
    {
        // Given : 
        int nonExistentId = 99999;
        
        // When : Suppression depuis l'API d'un produit qui n'existe pas
        IActionResult action = _productController.DeleteProduct(nonExistentId).GetAwaiter().GetResult();
        
        // Then : Test sur le type de action.result (NotFound)
        Assert.IsNotNull(action);
        Assert.IsInstanceOfType(action, typeof(NotFoundResult));
    }
    
    // [TestCleanup]
    // public void Cleanup()
    // {
    //     CleanupDatabase();
    //     _context?.Dispose();
    // }

    // private void CleanupDatabase()
    // {
    //     if (_context != null)
    //     {
    //         try
    //         {
    //             var allProducts = _context.Products.ToList();
    //             _context.Products.RemoveRange(allProducts);
    //             _context.SaveChanges();
    //         }
    //         catch (Exception ex)
    //         {
    //             System.Diagnostics.Debug.WriteLine($"Erreur lors du nettoyage : {ex.Message}");
    //         }
    //     }
    // }
}