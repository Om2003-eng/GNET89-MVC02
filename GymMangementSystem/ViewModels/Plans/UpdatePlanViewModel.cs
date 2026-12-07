using System.ComponentModel.DataAnnotations;

namespace GymMangementSystem.ViewModels.Plans
{
    public class UpdatePlanViewModel
    {

        [Display(Name ="Plan")]
        public string PlanName { get; set; } = string.Empty;
        [Required(ErrorMessage ="Description is required")]
        [StringLength(200,MinimumLength =5,ErrorMessage ="Description Must be Between 5 and 200")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration  is required")]
        [Display(Name="Duration(Days)")]
        [Range(1,365,ErrorMessage="Duration Must Be Between 1 and 365")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price  is required")]
        [Display(Name = "Price(EGP)")]
        [Range(0.01, 10000, ErrorMessage = "Price Must Be Greater than 0")]
        public decimal Price { get; set; }
    }
}
