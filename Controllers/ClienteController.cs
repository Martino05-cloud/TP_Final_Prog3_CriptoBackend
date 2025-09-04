using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaCriptomonedas.Models;
using SistemaCriptomonedas.ModelsDTOS;

namespace SistemaCriptomonedas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly AppDbContext _Context;
        public ClienteController(AppDbContext context)
        {
            _Context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetClientes()
        {
            return await _Context.Clientes.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<IEnumerable<ClienteDTO>>> Post(ClienteDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.Email))
            {
                return BadRequest("Nombre y email son obligatorios.");
            }

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Email = dto.Email
            };

            _Context.Clientes.Add(cliente);
            await _Context.SaveChangesAsync();

            return Ok(cliente);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientePorId(int id)
        {
            var cliente = await _Context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return Ok(cliente);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClientePorID(int id, EditarClienteDTO cliente)
        {
            if (id != cliente.Id)
            {
                return BadRequest("El id del cliente no existe");
            }
            var clienteExistente = await _Context.Clientes.FindAsync(id);
            if (clienteExistente == null)
                return NotFound();

            clienteExistente.Nombre = cliente.Nombre;
            clienteExistente.Email = cliente.Email;

            await _Context.SaveChangesAsync();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _Context.Clientes.FindAsync(id);
            if (cliente == null)
                return NotFound();

            _Context.Clientes.Remove(cliente);
            await _Context.SaveChangesAsync();

            return NoContent();
        }
      
    }
}
