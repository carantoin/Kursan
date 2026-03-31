using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kursan.Models;
using Kursan.Services;

namespace Kursan.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService customerService;

        public CustomerController(CustomerService service)
        {
            customerService = service;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAllClients()
        {
            var clients = await customerService.GetAll();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetClientById(int id)
        {
            var client = await customerService.GetById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }
        [HttpPost]
        public async Task<ActionResult<Customer>> CreateClient([FromBody] Customer client)
        {
            await customerService.Create(client);
            return CreatedAtAction(nameof(GetClientById), new { id = client.Id }, client);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Customer>> UpdateClient(int id, [FromBody] Customer client)
        {
            if (client.Id != id) return BadRequest();
            await customerService.Update(client);
            return Ok(client);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await customerService.Delete(id);
            return NoContent();
        }
    }
}