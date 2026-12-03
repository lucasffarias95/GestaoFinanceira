using GestaoFinanceira.Api.Models;

namespace GestaoFinanceira.Api.Repositories;

public interface ICategoriaRepository
{
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task<List<Categoria>> ObterTodasAsync();
    Task<bool> ExistePorNomeAsync(string nome);
}