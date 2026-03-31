using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursan.Models;
using Kursan.Services;

namespace Kursan.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SaleController : ControllerBase
    {
        private readonly SaleService saleService;

        public SaleController(SaleService service)
        {
            saleService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sale>>> GetAllClients()
        {
            var clients = await saleService.GetAll();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Sale>> GetClientById(int id)
        {
            var client = await saleService.GetById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }
        [HttpPost]
        public async Task<ActionResult<Sale>> CreateClient([FromBody] Sale client)
        {
            await saleService.Create(client);
            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Sale>> UpdateClient(int id, [FromBody] Sale    client)
        {
            if (client.Id != id) return BadRequest();
            await saleService.Update(client);
            return Ok(client);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await saleService.Delete(id);
            return NoContent();
        }
    }
}