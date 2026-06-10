using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_API.Data;
using Web_API.Models;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var prod=await _context.Products.ToListAsync();
            return Ok(prod);
        }

        [HttpGet("{id}", Name = "GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var prod = await _context.Products.SingleOrDefaultAsync(p => p.Id == id);
            if (prod == null)
            {
                return NotFound();
            }
            return Ok(prod);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product pr)
        {
            try
            {
                pr.Id = 0;
                _context.Products.Add(pr);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetById", new { id = pr.Id }, pr);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message); // ← shows real error in Swagger
            }
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, Product pr)
        {
            if (id != pr.Id) return BadRequest();
            _context.Entry(pr).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
