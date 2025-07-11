using BidsRegistrationAPI.Models.Entities;

namespace BidsRegistrationAPI.Models.DTOs
{
    public class AddItemLicitacaoDto
    {
        public required Guid LicitacaoId { get; set; }
        public required Guid ItemGenericoRefId { get; set; }
        public required decimal Quantidade { get; set; }
        public required decimal PrecoUnitarioEstimado { get; set; }
        public string DescricaoComplementar { get; set; } = string.Empty;
    }
}
