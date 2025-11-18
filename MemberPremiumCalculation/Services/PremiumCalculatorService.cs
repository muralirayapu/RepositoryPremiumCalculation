namespace MemberPremiumCalculation.Services
{
    public class PremiumCalculatorService
    {
        public decimal CalculatePremium(decimal sumInsured, int age, decimal ratingFactor)
        {
            // Formula: (Death Cover * Rating * Age) / 1000 * 12
            return Math.Round((sumInsured * ratingFactor * age) / 1000 * 12, 2);
        }
    }
}
