using System.ComponentModel.DataAnnotations;

namespace HandsOnEvaluationTaskAPI.Models
{
    public class SiteMaster
    {
        public Guid UniqueID { get; set; }

        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public int ProjectID { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Total Floor Planned must be Greater than 0")]
        public double TotalFloorsPlanned { get; set; }
        public int CompletedFloors { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModifiedDate { get; set; }
    }
}
