using GymMangementSystem.Data;
using GymMangementSystem.Models;
using GymMangementSystem.Respiratories.Classes;
using GymMangementSystem.Respiratories.Interfaces;
using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlanController : Controller
    {


        private readonly IPlanService _PlanService;

        public PlanController(IPlanService PlanService)
        {
            _PlanService = PlanService;
        }

        public async Task <IActionResult> Index(CancellationToken ct)
        {
            var Plans = await _PlanService.GetAllPlansAsync(ct);
            var PlansViewModel = Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return View(PlansViewModel);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct) 
        {
            var result = await _PlanService.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited";
                return RedirectToAction(nameof(Index));
            }

            return View(result);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
            var result = await _PlanService.UpdatePlanAsync(id,UpdatedPlan,ct);

            if (!result)
            {
                ModelState.AddModelError("","Failed To Update this Plan");
                return View(UpdatedPlan);
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));





        }


        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct)
        {
            var result= await _PlanService.ToggleActivationAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Statues Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Statues";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
