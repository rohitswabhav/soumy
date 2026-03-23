using System.ComponentModel.DataAnnotations;

namespace HandsOnEvaluationTaskAPI.DTOs
{
    public class ProjectRequestDTO : IValidatableObject
    {
        [Range(0, double.MaxValue, ErrorMessage = "Amount Spend Cannot be negative")]
        public double AmountSpent { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Total Budget must be Greater than 0")]
        public double TotalBudget { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(AmountSpent > TotalBudget)
            {
                yield return new ValidationResult("Amount Spent cannot be greater than Total Budget", new[] { nameof(AmountSpent), nameof(TotalBudget) });
            }
        }
    }
}
