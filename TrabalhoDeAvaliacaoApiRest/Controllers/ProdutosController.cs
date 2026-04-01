using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrabalhoApi.Models;
using TrabalhoApi.Data;

namespace TrabalhoApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProdutosController : Controller
{

    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Produto>>> GetAllAsync()
    {

        var produtos = await _context.Produtos.AsNoTracking().ToListAsync();
        return Ok(produtos);

    }

    [HttpGet("{id:int}", Name = "GetProdutoByID")]
    public async Task<ActionResult<Produto>> GetByIdAsync(int id)
    {

        var produto = await _context.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);

        if (produto is null)
        {
            return NotFound();
        }

        return Ok(produto);

    }

    [HttpPost]
    public async Task<ActionResult<Produto>> CreateAsync(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return CreatedAtRoute("GetProdutoByID", new { id = produto.Id }, produto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, Produto produto)
    {
        if (id != produto.Id) 
            return BadRequest("Id do corpo diferente do parametro");

        var existe = await _context.Produtos.FindAsync(id);
        if (existe is null) 
            return NotFound();

        existe.Nome = produto.Nome;
        existe.Preco = produto.Preco;
        existe.Estoque = produto.Estoque;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteAsync(int id)
        {

            var produto = await _context.Produtos.FindAsync(id);
            if (produto is null) return NotFound();

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return NoContent();
        }  

}

