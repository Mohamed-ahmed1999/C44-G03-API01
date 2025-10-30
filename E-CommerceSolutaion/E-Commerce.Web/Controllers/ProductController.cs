using E_Commerce.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int Id)
        {
            if (Id == 1)
            return NotFound();
            return new Product() { Id = Id, Name = "Test" };
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll(string name)
        {
            return new List<Product>();
            
        }

        [HttpPost]
        public ActionResult<Product> AddProduct(Product item)
        {
            return item;
        }

        [HttpPut]
        public ActionResult<Product> UpdateProduct(Product item)
        {
            return item;
        }

        [HttpDelete]
        public ActionResult<Product> DeleteProduct(Product item)
        {
            return item;
        }
    }
}
