using altenshopback.Data;
using altenshopback.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace altenshopback.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ProductsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_db.Products.ToList());

        [HttpPost]
        public IActionResult Create(Product p)
        {
            if (User.FindFirstValue(ClaimTypes.Email) != "admin@admin.com")
                return Forbid();

            _db.Products.Add(p);
            _db.SaveChanges();
            return Ok(true);
        }

        [HttpPatch("{id}")]
        public IActionResult Update(int id, Product p)
        {
            if (User.FindFirstValue(ClaimTypes.Email) != "admin@admin.com")
                return Forbid();

            _db.Products.Update(p);
            _db.SaveChanges();
            return Ok(true);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (User.FindFirstValue(ClaimTypes.Email) != "admin@admin.com")
                return Forbid();

            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            _db.Products.Remove(product);
            _db.SaveChanges();
            return Ok(true);
        }
    }

}
