using ExoApi.Domain.Entities;
using ExoApi.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly ExoApiContext _context;

    public LivrosController(ExoApiContext context)
    {
        _context = context;
    }

    // GET: api/livros
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var livros = await _context.Livros.AsNoTracking().ToListAsync();
        return Ok(livros);
    }

    // GET: api/livros/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var livro = await _context.Livros.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
        if (livro == null) return NotFound(new { mensagem = "Livro não encontrado." });
        return Ok(livro);
    }

    // POST: api/livros
    [HttpPost]
    public async Task<IActionResult> Post(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            return BadRequest(new { mensagem = "O título é obrigatório." });

        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = livro.Id }, livro);
    }

    // PUT: api/livros/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Livro livro)
    {
        if (id != livro.Id)
            return BadRequest(new { mensagem = "O id da URL não corresponde ao id do corpo." });

        var existe = await _context.Livros.AnyAsync(l => l.Id == id);
        if (!existe) return NotFound(new { mensagem = "Livro não encontrado." });

        _context.Entry(livro).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/livros/{id}
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var livro = await _context.Livros.FirstOrDefaultAsync(l => l.Id == id);
        if (livro == null) return NotFound(new { mensagem = "Livro não encontrado." });

        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
