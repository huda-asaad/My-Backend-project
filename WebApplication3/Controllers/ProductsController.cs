using Microsoft.AspNetCore.Mvc;
using WebApplication3.Data;
using System.Collections.Generic;
using System.Linq;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ✅ Get All Products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> Get()
        {
            var records = _dbContext.Products.ToList();
            return Ok(records);
        }

        // ✅ Get Product By Id
        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            var product = _dbContext.Products.Find(id);
            return product == null ? NotFound() : Ok(product);
        }


        // ✅ Update Product
        [HttpPut]
        public ActionResult UpdateProduct(Product product)
        {
            var existingProduct = _dbContext.Products.Find(product.Id);
            if (existingProduct == null)
                return NotFound();

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.ImagePath = product.ImagePath;

            _dbContext.SaveChanges();
            return Ok();
        }

        // ✅ Delete Product
        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var existingProduct = _dbContext.Products.Find(id);
            if (existingProduct == null)
                return NotFound();

            _dbContext.Products.Remove(existingProduct);
            _dbContext.SaveChanges();

            return Ok();
        }
    }
}