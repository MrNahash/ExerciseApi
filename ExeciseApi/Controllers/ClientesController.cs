using ExeciseApi.Data;
using ExeciseApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ExeciseApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController(ClienteDbContext context) : ControllerBase
    {
        private readonly ClienteDbContext _context = context;

        //Funciones CRUD para la entidad Cliente
        //Funcion GET para obtener todos los clientes
        [HttpGet]
        public async Task<ActionResult<List<Cliente>>> GetClientes()
        {
            try
            {
                return Ok(await _context.Clientes.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
        //Funcion GET para obtener un cliente por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Cliente>> GetClienteById(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente == null)
                    return NotFound($"Cliente con ID {id} no encontrado");
                return Ok(cliente);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
        //Funcion POST para agregar un nuevo cliente
        [HttpPost]
        public async Task<ActionResult<Cliente>> AddCliente(Cliente newCliente)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (newCliente is null)
                    return BadRequest();

                _context.Clientes.Add(newCliente);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetClienteById), new { id = newCliente.Id }, newCliente);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Error al crear nuevo cliente: {ex.InnerException?.Message??ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
        //Funcion PUT para actualizar un cliente existente
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCliente(int id, Cliente updatedCliente)
        {
            try
            {
                if (id != updatedCliente.Id)
                    return BadRequest("ID del cliente no coincide");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                // Validar email único excluyendo el actual
                var emailExiste = await _context.Clientes
                    .AnyAsync(c => c.Correo == updatedCliente.Correo && c.Id != id);

                if (emailExiste)
                    return BadRequest("El correo electrónico ya está registrado");

                // Verificar si el cliente existe
                var clienteExistente = await _context.Clientes.FindAsync(id);

                if (clienteExistente == null)
                    return NotFound($"Cliente con ID {id} no encontrado");

                // Actualizar los campos del cliente existente
                clienteExistente.Nombre = updatedCliente.Nombre;
                clienteExistente.Correo = updatedCliente.Correo;
                clienteExistente.Telefono = updatedCliente.Telefono;

                _context.Entry(clienteExistente).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clientes.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }

        }
        //Funcion DELETE para eliminar un cliente por ID
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCliente(int id)
        {
            try
            {
                var cliente = await _context.Clientes.FindAsync(id);
                if (cliente is null)
                    return NotFound($"Cliente con ID {id} no encontrado");

                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
