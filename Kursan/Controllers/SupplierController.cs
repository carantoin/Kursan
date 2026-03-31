using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursan.Models;
using Kursan.Services;

namespace Kursan.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class SupplierController : ControllerBase
    {
        private readonly SupplierService supplierService;

        public SupplierController(SupplierService service)
        {
            supplierService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetAllClients()
        {
            var clients = await supplierService.GetAll();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetClientById(int id)
        {
            var client = await supplierService.GetById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }
        [HttpPost]
        public async Task<ActionResult<Supplier>> CreateClient([FromBody] Supplier client)
        {
            await supplierService.Create(client);
            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Supplier>> UpdateClient(int id, [FromBody] Supplier client)
        {
            if (client.Id != id) return BadRequest();
            await supplierService.Update(client);
            return Ok(client);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await supplierService.Delete(id);
            return NoContent();
        }
    }
}