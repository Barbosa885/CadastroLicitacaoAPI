namespace BidsRegistrationAPI.Models.DTOs
{
    public class UpdateLicitacaoDto
    {
        public required string CodigoComprador { get; set; } = string.Empty;
        public string Observacoes { get; set; } = string.Empty;
        public required string Resumo { get; set; } = string.Empty;
        public required string NumeroLicitacao { get; set; } = string.Empty;
    }
}
