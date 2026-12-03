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

    public async Task<List<Categoria>> ObterTodasAsync()
    {
        return await _context.Categorias.ToListAsync();
    }

    public async Task<bool> ExistePorNomeAsync(string nome)
    {
        return await _context.Categorias.AnyAsync(c => c.Nome == nome);
    }
}