using MemberPremiumCalculation.Services;
using Xunit;
using FluentAssertions;

namespace MemberPremiumCalculation.Tests.Services
{
    public class PremiumCalculatorServiceTests
    {
        private readonly PremiumCalculatorService _service;

        public PremiumCalculatorServiceTests()
        {
            _service = new PremiumCalculatorService();
        }

        [Fact]
        public void CalculatePremium_Should_Return_Correct_Value()
        {
            // Arrange
            decimal sumInsured = 100000;
            int age = 30;
            decimal factor = 1.50m;

            // Act
            var result = _service.CalculatePremium(sumInsured, age, factor);

            // Assert
            result.Should().Be(5400m);
        }

        [Fact]
        public void CalculatePremium_With_Zero_SumInsured_Should_Return_Zero()
        {
            var result = _service.CalculatePremium(0, 30, 1.5m);
            result.Should().Be(0);
        }

        [Fact]
        public void CalculatePremium_With_Zero_Age_Should_Return_Zero()
        {
            var result = _service.CalculatePremium(100000, 0, 1.5m);
            result.Should().Be(0);
        }
    }
}
