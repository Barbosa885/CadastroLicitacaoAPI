namespace BidsRegistrationAPI.Models.DTOs
{
    public class UpdateItemGenericoDto
    {
        public required string Nome { get; set; } = string.Empty;
        public required string DescricaoTecnicaDetalhada { get; set; } = string.Empty;
        public required string UnidadeMedida { get; set; } = string.Empty;
        public decimal? PrecoReferenciaPadrao { get; set; }
    }
}
