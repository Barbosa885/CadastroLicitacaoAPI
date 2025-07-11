namespace BidsRegistrationAPI.Models.DTOs
{
    public class AddLicitacaoDto
    {
        public required DateTime DataHoraAberturaProcesso { get; set; }
        public required string CodigoComprador { get; set; } = string.Empty;
        public required DateTime DataHoraInicioPropostas { get; set; }
        public required DateTime DataHoraFimPropostas { get; set; }
        public string Observacoes { get; set; } = string.Empty;
        public required string Resumo { get; set; } = string.Empty;
        public required string NumeroLicitacao { get; set; } = string.Empty;

    }
}
