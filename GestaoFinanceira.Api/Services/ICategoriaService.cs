using GestaoFinanceira.Api.Models;

namespace GestaoFinanceira.Api.Services;

public interface ICategoriaService
{
    Task<Categoria> CriarAsync(Categoria categoria);
    Task<List<Categoria>> ObterTodasAsync();
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<Categoria?> AtualizarAsync(int id, Categoria categoriaAtualizada);
    Task<bool> RemoverAsync(int id);
}