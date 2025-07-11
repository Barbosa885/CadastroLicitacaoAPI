namespace BidsRegistrationAPI.Models.Entities
{
    public class Licitacao
    {
        public Guid Id { get; set; }
        public required DateTime DataHoraCadastro { get; set; }
        public required DateTime DataHoraAberturaProcesso { get; set; }
        public required string CodigoComprador { get; set; } = string.Empty;
        public required DateTime DataHoraInicioPropostas { get; set; }
        public required DateTime DataHoraFimPropostas { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public required string Resumo { get; set; } = string.Empty;
        public required string NumeroLicitacao { get; set; } = string.Empty;
        // public ICollection<ItemLicitacao> ItensLicitacao { get; set; } = new List<ItemLicitacao>();
    }
}
