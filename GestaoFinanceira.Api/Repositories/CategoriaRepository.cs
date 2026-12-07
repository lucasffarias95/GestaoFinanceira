using GestaoFinanceira.Api.Models;
using GestaoFinanceira.Api.Repositories;
using GestaoFinanceira.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoFinanceira.Api.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;
    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Categoria> AdicionarAsync(Categoria categoria)
    {
        await _context.Categorias.AddAsync(categoria);
        await _context.SaveChangesAsync();
        return categoria;
    }
    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        return await _context.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Categoria>> ObterTodasAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<bool> ExistePorNomeAsync(string nome)
    {
        return await _context.Categorias.AnyAsync(c => c.Nome == nome);
    }

    public async Task<bool> ExisteComNomeAsync(string nome, int? ignorarId = null)
    {
        var query = _context.Categorias.AsNoTracking().Where(c => c.Nome == nome);

        if (ignorarId.HasValue)
            query = query.Where(c => c.Id != ignorarId.Value);
        return await query.AnyAsync();
    }
    public async Task AtualizarAsync(Categoria categoria)
    {
        _context.Categorias.Update(categoria);
        await _context.SaveChangesAsync();
    }
    public async Task RemoverAsync(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();
    }
}