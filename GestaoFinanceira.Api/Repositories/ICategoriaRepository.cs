using GestaoFinanceira.Api.Models;

namespace GestaoFinanceira.Api.Repositories;

public interface ICategoriaRepository
{
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task<List<Categoria>> ObterTodasAsync();
    Task<bool> ExistePorNomeAsync(string nome);
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<bool> ExisteComNomeAsync( string nome, int? ignorarId = null);
    Task AtualizarAsync(Categoria categoria);
    Task RemoverAsync(Categoria categoria);
}