using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HandsOnEvaluationTaskAPI.Models.Enums
{
    public class ProjectEnums
    {
        public enum ProjectStatus
        {
            InProgress = 1,
            Completed = 2,
            OnHold = 3,
            Cancelled = 4
        }

        public enum ProjectHealthStatus
        {

            OnTrack = 1,

            [Display(Name = "Over Budget")]
            OverBudget = 2,

            [Display(Name = "Critical Delay")]
            CriticalDelay = 3,

            [Display(Name = "Need Monitoring")]
            NeedMonitoring = 4
        }
    }
}
