using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoApi.Models;
using TrabalhoApi.Data;

namespace TrabalhoApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ClientesController : Controller
{

    private readonly AppDbContext _context;

    public ClientesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Cliente>>> GetAllAsync()
    {

        var clientes = await _context.Clientes.AsNoTracking().ToListAsync();
        return Ok(clientes);

    }

    [HttpGet("{id:int}", Name = "GetClienteByID")]
    public async Task<ActionResult<Cliente>> GetByIdAsync(int id)
    {

        var cliente = await _context.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
        {
            return NotFound();
        }

        return Ok(cliente);

    }

    [HttpPost]
    public async Task<ActionResult<Cliente>> CreateAsync(Cliente cliente)
    {

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetClienteByID", new { id = cliente.Id }, cliente);

    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Cliente cliente)
    {
        if (id != cliente.Id)
        {
            return BadRequest("Id do corpo diferente do parametro");
        }

        var existe = await _context.Clientes.FindAsync(id);
        if (existe is null)
        {
            return NotFound();
        }

        existe.Nome = cliente.Nome;
        existe.Email = cliente.Email;
        existe.Idade = cliente.Idade;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
        {

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente is null) return NotFound();

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        } 

}