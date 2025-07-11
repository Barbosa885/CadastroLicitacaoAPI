namespace BidsRegistrationAPI.Models.DTOs
{
    public class UpdateItemLicitacaoDto
    {
        public required decimal Quantidade { get; set; }
        public required decimal PrecoUnitarioEstimado { get; set; }
        public string DescricaoComplementar { get; set; } = string.Empty;

    }
}
