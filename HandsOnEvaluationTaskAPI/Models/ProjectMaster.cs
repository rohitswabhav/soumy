using HandsOnEvaluationTaskAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace HandsOnEvaluationTaskAPI.Models
{
    public class ProjectMaster
    {
        public Guid UniqueID { get; set; }

        [Key]
        public int ID { get; set; }
        [Required]
        public string ProjectCode { get; set; }
        [Required]
        public string ProjectName { get; set; }
        [Required]
        public string ProjectManager { get; set; }
        [Required]
        public string ProjectDescription { get; set; }

        [Range(0,double.MaxValue,ErrorMessage ="Total Budget must be Greater than 0")]
        [Required]
        public double ProjectBudget { get; set; }
        public ProjectEnums.ProjectStatus ProjectStatus { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedBy { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
