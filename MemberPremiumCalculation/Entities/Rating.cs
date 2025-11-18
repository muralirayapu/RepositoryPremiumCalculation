using MemberPremiumCalculation.Models;

namespace MemberPremiumCalculation.Entities
{
    public class Rating
    {
        public int RatingId { get; set; }
        public string RatingName { get; set; }
        public decimal Factor { get; set; }

        public ICollection<Occupation> Occupations { get; set; }
    }
}
