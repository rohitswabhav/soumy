using HandsOnEvaluationTaskAPI.DTOs;

namespace HandsOnEvaluationTaskAPI.Repositories.IRepositories
{
    public interface IDashboardProgressRepository
    {
        Task<string> GetProgressAsync();

        Task<int> CalculateProgress(ProgressResponseDTO responseDTO);
    }
}
