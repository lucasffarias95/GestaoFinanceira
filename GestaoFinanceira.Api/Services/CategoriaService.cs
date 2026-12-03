using GestaoFinanceira.Api.Models;
using GestaoFinanceira.Api.Repositories;

namespace GestaoFinanceira.Api.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaRepository _categoriaRepository;
    public CategoriaService(ICategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }
    
    public async Task<Categoria> CriarAsync(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nome))
            throw new ArgumentException("O nome da categoria da categoria é obrigatório.");

        var nomeNormalizado = categoria.Nome.Trim();
        if (await _categoriaRepository.ExistePorNomeAsync(nomeNormalizado))
            throw new InvalidOperationException("Já existe uma categoria com o mesmo nome.");
        
        categoria.Nome = nomeNormalizado;
        return await _categoriaRepository.AdicionarAsync(categoria);
    }

    public async Task<List<Categoria>> ObterTodasAsync()
    {
        return await _categoriaRepository.ObterTodasAsync();
    }
}