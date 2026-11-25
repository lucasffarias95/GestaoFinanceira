using GestaoFinanceira.Api.Enums;

namespace GestaoFinanceira.Api.Models
{
    public class Transacao
    {
        public int Id {get; set;}
        public string? Descricao {get; set;}
        public decimal Valor {get; set;}
        public DateTime Data {get; set;}
        public ETipoTransacao Tipo {get; set;}
        public int CategoriaId {get; set;}
        public Categoria? Categoria {get; set;} = null;

    }
}