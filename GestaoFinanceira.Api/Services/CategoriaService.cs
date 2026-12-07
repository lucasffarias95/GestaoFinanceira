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
    public async Task<Categoria?> ObterPorIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("O ID da categoria deve ser maior que zero.");
        return await _categoriaRepository.ObterPorIdAsync(id);
    }
    
    public async Task<Categoria?> AtualizarAsync( int id, Categoria categoriaAtualizada)
    {
        if ( id <= 0)
            throw new ArgumentException("O ID da categoria deve ser maior que zero.");

        if ( categoriaAtualizada is null || string.IsNullOrWhiteSpace(categoriaAtualizada.Nome))
            throw new ArgumentException("O nome da categoria é obrigatório.");

        var nomeLimpo = categoriaAtualizada.Nome.Trim();

        var categoriaExistente = await _categoriaRepository.ObterPorIdAsync(id);

        if ( categoriaExistente is null)
            return null;
        
        var duplicada = await _categoriaRepository.ExisteComNomeAsync(nomeLimpo, ignorarId : id);
        if (duplicada)
            throw new InvalidOperationException("Já existe uma categoria com o mesmo nome.");

        categoriaExistente.Nome = nomeLimpo;
        await _categoriaRepository.AtualizarAsync(categoriaExistente);
        return categoriaExistente;
    }
    
    public async Task<bool> RemoverAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("O ID da categoria deve ser maior que zero.");

        var categoria = await _categoriaRepository.ObterPorIdAsync(id);
        if ( categoria is null)
            return false;

        await _categoriaRepository.RemoverAsync(categoria);
        return true;
    }
}