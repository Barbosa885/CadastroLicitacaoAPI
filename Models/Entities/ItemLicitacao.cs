using System;
namespace BidsRegistrationAPI.Models.Entities
{
    public class ItemLicitacao
    {
        public Guid Id { get; set; }
        public required Guid LicitacaoId { get; set; }
        public Licitacao? Licitacao { get; set; }
        public required Guid ItemGenericoRefId { get; set; }
        public ItemGenerico? ItemGenerico { get; set; }
        public required decimal Quantidade { get; set; }
        public required decimal PrecoUnitarioEstimado { get; set; }
        public string DescricaoComplementar { get; set; } = string.Empty;
    }
}

