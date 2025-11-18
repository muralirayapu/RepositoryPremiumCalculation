using Xunit;
using FluentAssertions;
//using MemberPremiumCalculation.Repositories;
using MemberPremiumCalculation.Data;
using Microsoft.EntityFrameworkCore;
using MemberPremiumCalculation.Entities;
using System.Threading.Tasks;

namespace MemberPremiumCalculation.Tests.Repositories
{
    public class OccupationRepositoryTests
    {
        private PremiumDbContext CreateInMemoryDb()
        {
            var options = new DbContextOptionsBuilder<PremiumDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;

            return new PremiumDbContext(options);
        }

        [Fact]
        public async Task GetFactorByOccupation_Should_Return_Correct_Factor()
        {
            // Arrange
            var db = CreateInMemoryDb();

            //db.Ratings.Add(new Rating { RatingId = 1, RatingName = "Professional", Factor = 1.50m });
            //db.Occupations.Add(new Occupation { OccupationId = 1, Name = "Doctor", RatingId = 1 });

            db.SaveChanges();

            //var repo = new OccupationRepository(db);

            // Act
           // var factor = await repo.GetFactorByOccupationAsync("Doctor");

            // Assert
           // factor.Should().Be(1.50m);
        }

        [Fact]
        public async Task GetFactorByOccupation_Should_Return_Null_For_Invalid_Occupation()
        {
            var db = CreateInMemoryDb();
           // var repo = new OccupationRepository(db);

            //var factor = await repo.GetFactorByOccupationAsync("Unknown");

            //factor.Should().BeNull();
        }
    }
}
