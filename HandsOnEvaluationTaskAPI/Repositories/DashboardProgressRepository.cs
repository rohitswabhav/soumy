using HandsOnEvaluationTaskAPI.DTOs;
using HandsOnEvaluationTaskAPI.Repositories.IRepositories;

namespace HandsOnEvaluationTaskAPI.Repositories
{
    public class DashboardProgressRepository : IDashboardProgressRepository
    {
        public Task<string> GetProgressAsync()
        {
            throw new NotImplementedException();
        }

        public Task<int> CalculateProgress(ProgressResponseDTO responseDTO)
        {
            var completion = responseDTO.TotalFloorPlanned > 0
                ? (int)(((double)responseDTO.FloorsCompleted / responseDTO.TotalFloorPlanned) * 100)
                : 0;

            return Task.FromResult(completion);
        }
    }
}
