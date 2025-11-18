namespace MemberPremiumCalculation.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }
        public int AgeNextBirthday { get; set; }
        public DateTime DateOfBirth { get; set; }
        public decimal DeathSumInsured { get; set; }

        public int OccupationId { get; set; }
        public Occupation Occupation { get; set; }
    }
}
