using MemberPremiumCalculation.Models;
using Microsoft.EntityFrameworkCore;


namespace MemberPremiumCalculation.Data
{
    public class PremiumDbContext: DbContext
    {
        public PremiumDbContext(DbContextOptions<PremiumDbContext> options) : base(options) { }

        public DbSet<PremiumInputModel> Members { get; set; }
        public DbSet<Occupation> Occupations { get; set; }
        public DbSet<Rating> Ratings { get; set; }
    }
}
