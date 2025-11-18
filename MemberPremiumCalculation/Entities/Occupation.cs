using MemberPremiumCalculation.Models;

namespace MemberPremiumCalculation.Entities
{
    public class Occupation
    {
        public int OccupationId { get; set; }
        public string Name { get; set; }

        public int RatingId { get; set; }
        public Rating Rating { get; set; }

        public ICollection<Member> Members { get; set; }
    }
}
