using Microsoft.AspNetCore.Mvc;
using Neghina_Constantin_Lab5.Models;
using Neghina_Constantin_Lab5.Services;
using System;
using System.Threading.Tasks;

namespace Nume_Prenume_Lab5.Controllers
{
    public class RiskPredictionController : Controller
    {
        private readonly IRiskPredictionService _riskService;

        public RiskPredictionController(IRiskPredictionService riskService)
        {
            _riskService = riskService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new RiskPredictionViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(RiskPredictionViewModel model)
        {


            try
            {

                var input = new RiskInput
                {

                    InspectionType = model.InspectionType ?? "Routine - Unscheduled",
                    ViolationDescription = model.ViolationDescription ?? "Violation"
                };

  
                var prediction = await _riskService.PredictRiskAsync(input);

 
                if (string.IsNullOrEmpty(prediction))
                {
                    model.PredictedRisk = "EROARE: API-ul a întors un rezultat NULL sau GOL!";
                }
                else
                {
                    model.PredictedRisk = prediction; 
                }
            }
            catch (Exception ex)
            {

                model.PredictedRisk = $"CRASH: {ex.Message}";
            }

            return View(model);
        }
    }
}