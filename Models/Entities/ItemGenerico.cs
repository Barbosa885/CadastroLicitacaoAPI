using System;
namespace BidsRegistrationAPI.Models.Entities
{
    public class ItemGenerico
    {
        public Guid Id { get; set; }
        public required string Nome { get; set; } = string.Empty;
        public required string DescricaoTecnicaDetalhada { get; set; } = string.Empty;
        public required string UnidadeMedida { get; set; } = string.Empty;
        public decimal? PrecoReferenciaPadrao { get; set; }
    }
}

