using BidsRegistrationAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BidsRegistrationAPI.Data
{
    public class BidsRegistrationAPIDbContext : DbContext
    {
        public BidsRegistrationAPIDbContext(DbContextOptions<BidsRegistrationAPIDbContext> options) : base(options)
        {
        }

        public DbSet<Licitacao> Licitacoes { get; set; }
        public DbSet<ItemGenerico> ItensGenericos { get; set; }
        public DbSet<ItemLicitacao> ItensLicitacoes { get; set; }
    }
}
