using catalogAPI_Meryem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace catalogAPI_Meryem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private static readonly List<Product> _products = new();
        private static int _nextId = 1;
        [HttpPost("create-product")]
        public IActionResult CreateProduct(Product product)
        {
            product.Id = _nextId++;
            _products.Add(product);
            return Ok(product);
        }
        [HttpGet("get-all")]
        public IActionResult GetAllProducts()
        {
            return Ok(_products);
        }
        [HttpGet("getbyid/{id}")]
        public IActionResult GetProductById(int id)
        {
            var prod = _products.FirstOrDefault(p => p.Id == id);

            if (prod == null)
                return NotFound();

            return Ok(prod);
        }



    }
}
