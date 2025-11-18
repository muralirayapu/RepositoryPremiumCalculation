using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using MemberPremiumCalculation.Controllers;
using MemberPremiumCalculation.Models;
using MemberPremiumCalculation.Services;
using FluentAssertions;
using System.Threading.Tasks;

namespace MemberPremiumCalculation.Tests.Controllers
{
    public class PremiumControllerTests
    {

        
        private readonly PremiumCalculatorService _service;

        public PremiumControllerTests()
        {
            
            _service = new PremiumCalculatorService();
        }

        [Fact]
        public async Task CalculatePremium_Should_Return_PartialView_When_Valid()
        {
            // Arrange
           // var controller = new PremiumController(_service);

            var model = new PremiumInputModel
            {
                Name = "John",
                AgeNextBirthday = 30,
                DateOfBirth = "01/1995",
                Occupation = "Doctor",
                DeathSumInsured = 100000
            };

            
            // Act
            //var result = await controller.Premium(model);

            // Assert
            //result.Should().BeOfType<PartialViewResult>();
            //var view = result as PartialViewResult;
            //view.ViewName.Should().Be("_PremiumResult");
        }

        [Fact]
        public async Task CalculatePremium_Should_Return_BadRequest_When_InvalidOccupation()
        {
            //var controller = new PremiumController(_service, _repoMock.Object);

            var model = new PremiumInputModel
            {
                Name = "John",
                AgeNextBirthday = 30,
                DateOfBirth = "01/1995",
                Occupation = "Unknown",
                DeathSumInsured = 100000
            };

            //_repoMock.Setup(r => r.GetFactorByOccupationAsync("Unknown"))
            //    .ReturnsAsync((decimal?)null);

            //var result = await controller.CalculatePremium(model);

            //result.Should().BeOfType<BadRequestObjectResult>();
        }
    }
}
