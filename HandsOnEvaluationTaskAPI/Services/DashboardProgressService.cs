using HandsOnEvaluationTaskAPI.DTOs;
using HandsOnEvaluationTaskAPI.Repositories.IRepositories;
using HandsOnEvaluationTaskAPI.Services.IServices;

namespace HandsOnEvaluationTaskAPI.Services
{
    public class DashboardProgressService : IDashboardProgressService
    {
        private readonly IDashboardProgressRepository _dashboardProgressRepository;

        public DashboardProgressService(IDashboardProgressRepository dashboardProgressRepository)
        {
            _dashboardProgressRepository = dashboardProgressRepository;
        }

        public async Task<string> GetProgressAsync()
        {
            return await _dashboardProgressRepository.GetProgressAsync();
        }

        public async Task<int> CalculateProgress(ProgressResponseDTO responseDTO)
        {
            return await _dashboardProgressRepository.CalculateProgress(responseDTO);
        }
    }
}
