using flash_card_api.Models;
using Microsoft.EntityFrameworkCore;

namespace flash_card_api.Datas
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vocabulary> Vocabularies => Set<Vocabulary>();
    }
}
