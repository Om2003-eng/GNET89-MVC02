using GymMangementSystem.Data;
using GymMangementSystem.Models;
using GymMangementSystem.Respiratories.Classes;
using GymMangementSystem.Respiratories.Interfaces;
using GymMangementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangementSystem.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;

        public PlanController(IPlanRepository planRepo,IMembershipRepository membershipRepository)
        {
            _planRepo= planRepo;
            _membershipRepo = membershipRepository;
        }

        public async Task <IActionResult> Index(CancellationToken ct)
        {
            var Plans = await _planRepo.GetAllAsync(ct);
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
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited";
               return RedirectToAction(nameof(Index));
            }

            var hasCurrentMemberships =await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited";
                return RedirectToAction(nameof(Index)); 
            }
            var viewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                TempData["ErrorMessage"] = "This Plan Can't be Edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;
            var Result = await _planRepo.UpdateAsync(ct);

            if (Result > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                ModelState.AddModelError(string.Empty,"Failed To Update Plan");
                return View(UpdatedPlan);
            }

         

        }

    }
}
