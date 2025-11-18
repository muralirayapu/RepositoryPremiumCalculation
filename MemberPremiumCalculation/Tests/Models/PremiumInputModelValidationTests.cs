using Xunit;
using FluentAssertions;
using MemberPremiumCalculation.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace MemberPremiumCalculation.Tests.Models
{
    public class PremiumInputModelValidationTests
    {
        private List<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            Validator.TryValidateObject(model, new ValidationContext(model), validationResults, true);
            return validationResults;
        }

        [Fact]
        public void Model_Should_Fail_When_Name_Is_Missing()
        {
            var model = new PremiumInputModel
            {
                AgeNextBirthday = 30,
                DateOfBirth = "01/1995",
                Occupation = "Doctor",
                DeathSumInsured = 100000
            };

            var errors = ValidateModel(model);
            errors.Count.Should().BeGreaterThan(0);
        }

        [Fact]
        public void Model_Should_Pass_When_All_Fields_Are_Present()
        {
            var model = new PremiumInputModel
            {
                Name = "John",
                AgeNextBirthday = 30,
                DateOfBirth = "01/1995",
                Occupation = "Doctor",
                DeathSumInsured = 100000
            };

            var errors = ValidateModel(model);
            errors.Count.Should().Be(0);
        }
    }
}
