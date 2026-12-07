using GymMangementSystem.Respiratories.Interfaces;
using GymMangementSystem.Services.Interfaces;
using GymMangementSystem.ViewModels.Plans;

namespace GymMangementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {

        private readonly  IPlanRepository _planRepo;
        private readonly IMembershipRepository _membershipRepo;



        public PlanService(IMembershipRepository membershipRepo, IPlanRepository planRepo)
        {
        
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }

    

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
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
            return PlansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return null;
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return null;
            }
            var viewModel = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return viewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
          var plan= await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
            {
                return false;
            }
            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hasCurrentMemberships && plan.IsActive)
            {
                return false;
            }

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct)>0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
           
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return false;
            }

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
            {
                return false;
            }
            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;
            var Result = await _planRepo.UpdateAsync(ct);
            return Result > 0;
        }
    }
}
