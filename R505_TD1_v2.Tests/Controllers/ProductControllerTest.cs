using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using R505_TD1_v2.Controllers;
using R505_TD1_v2.Models;
using R505_TD1_v2.Models.EntityFramework;
using R505_TD1_v2.Models.Repository;

namespace R505_TD1_v2.Tests.Controllers;

[TestClass]
[TestSubject(typeof(ProductController))]
public class ProductControllerTest
{
    private ProductsdbContext _context;
    private ProductController _controller;
    private IDataRepository<Product> _repository;

    [TestInitialize]
    public void Init()
    {
        _context = new ProductsdbContext();
        _repository = new ProductManager(_context);
        _controller = new ProductController(_repository);
    }
    
    [TestMethod]
    public void METHOD()
    {
        
    }
}