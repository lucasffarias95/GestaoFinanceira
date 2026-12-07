using GestaoFinanceira.Api.Models;
using GestaoFinanceira.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestaoFinanceira.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriaController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;
    public CategoriaController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Categoria>>> ObterTodas()
    {
        var categorias = await _categoriaService.ObterTodasAsync();
        return Ok(categorias);
    }

    [HttpPost]
    public async Task<ActionResult<Categoria>> Criar([FromBody] Categoria categoria){
        try
        {
            var categoriaCriada = await _categoriaService.CriarAsync(categoria);
            return CreatedAtAction(nameof(ObterTodas), new { id = categoriaCriada.Id }, categoriaCriada);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Categoria>> ObterPorId(int id)
    {
        try
        {
            var categoria = await _categoriaService.ObterPorIdAsync(id);
            
            if(categoria is null)
                return NotFound(new { message = $"Categoria não encontrada."});

            return Ok (categoria);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Categoria>> Atualizar(int id, [FromBody] Categoria categoria)
    {
        try
        {
            var atualizada = await _categoriaService.AtualizarAsync(id, categoria);
            if (atualizada is null)
                return NotFound(new { message = "Categoria não encontrada."});
            return Ok(atualizada);
        }
        catch(ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Remover(int id)
    {
        try
        {
            var removida = await _categoriaService.RemoverAsync(id);
            if (!removida)
                return NotFound(new { message = "Categoria não encontrada."});

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
