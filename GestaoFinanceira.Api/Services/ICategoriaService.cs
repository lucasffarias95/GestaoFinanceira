using GestaoFinanceira.Api.Models;

namespace GestaoFinanceira.Api.Services;

public interface ICategoriaService
{
    Task<Categoria> CriarAsync(Categoria categoria);
    Task<List<Categoria>> ObterTodasAsync();
}