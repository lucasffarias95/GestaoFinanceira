namespace GestaoFinanceira.Api.Models
{
    public class Categoria
    {
        public int Id { get; set;}
        public string? Nome { get; set;}
        public ICollection<Transacao> Transacoes = new List<Transacao>();
    }
}