using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursan.Models;
using Kursan.Services;

namespace Kursan.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService productService;

        public ProductController(ProductService service)
        {
            productService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllClients()
        {
            var clients = await productService.GetAll();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetClientById(int id)
        {
            var client = await productService.GetById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }
        [HttpPost]
        public async Task<ActionResult<Product>> CreateClient([FromBody] Product client)
        {
            await productService.Create(client);
            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Product>> UpdateClient(int id, [FromBody] Product client)
        {
            if (client.Id != id) return BadRequest();
            await productService.Update(client);
            return Ok(client);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await productService.Delete(id);
            return NoContent();
        }
    }
}