using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static HandsOnEvaluationTaskAPI.Models.Enums.ProjectEnums;

namespace HandsOnEvaluationTaskAPI.Models
{
    public class ProjectHealth
    {
        public Guid UniqueID { get; set; }
        public int ID { get; set; }

        public ProjectMaster Project { get; set; }

        [ForeignKey("Project")]
        public int ProjectID { get; set; }
        public bool IsBudgetExceeded { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Amount Spend must be Greater than 0")]
        public decimal AmountSpend { get; set; }
        public ProjectHealthStatus ProjectHealthStatus { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedDate { get; set; } = DateTime.Now;
    }
}
