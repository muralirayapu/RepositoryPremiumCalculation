using System.ComponentModel.DataAnnotations;

namespace MemberPremiumCalculation.Models
{
    public class PremiumInputModel
    {
        
        [Required]
        public string Name { get; set; }

        [Required]
        public int AgeNextBirthday { get; set; }

        [Required]
        [Display(Name = "Date of Birth (MM/YYYY)")]
        public string DateOfBirth { get; set; }

        [Required]
        public string Occupation { get; set; }

        [Required]
        public decimal DeathSumInsured { get; set; }
    }
}
