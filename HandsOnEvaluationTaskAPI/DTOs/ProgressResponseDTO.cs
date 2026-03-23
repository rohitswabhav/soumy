namespace HandsOnEvaluationTaskAPI.DTOs
{
    public class ProgressResponseDTO
    {
        public int ProjectID { get; set; }
        public int TotalFloorPlanned { get; set; }
        public double TotalBudget { get; set; }
        public int AmountSpend { get; set; }
        public int FloorsCompleted { get; set; }
    }
}
