namespace HandsOnEvaluationTaskAPI.Services.IServices
{
    public interface IDashboardProgressService
    {
        Task<string> GetProgressAsync();
        Task<int> CalculateProgress(ProgressResponseDTO responseDTO);
    }
}
