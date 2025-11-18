using MemberPremiumCalculation.MockApi;
using MemberPremiumCalculation.Models;
using MemberPremiumCalculation.Services;
using Microsoft.AspNetCore.Mvc;

namespace MemberPremiumCalculation.Controllers
{
    public class PremiumController : Controller
    {
        private readonly PremiumCalculatorService _service;

        public PremiumController()
        {
            _service = new PremiumCalculatorService();
        }
        public IActionResult Index()
        {
            ViewBag.Occupations = OccupationApiStub.Occupations.Keys.ToList();
            return View(new PremiumInputModel());
        }
        [HttpPost]
        public IActionResult CalculatePremium(PremiumInputModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Invalid input");

            decimal? factor = OccupationApiStub.GetFactorByOccupation(model.Occupation);
            if (factor == null) return BadRequest("Invalid occupation");

            var premium = _service.CalculatePremium(model.DeathSumInsured, model.AgeNextBirthday, factor.Value);

            return PartialView("_PremiumResult", new PremiumResultModel
            {
                MonthlyPremium = premium
            });
        }
    }
}
