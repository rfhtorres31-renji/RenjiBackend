using System.Threading.Tasks;
using System.Collections.Generic;
using renjibackend.Models;

namespace renjibackend.Interfaces
{
    public interface ICache
    {
        Task<object> GetIncidentReportsList();
        Task<List<IncidentReport>> GetReportCounts();
        Task<object> GetTopIncidentReports();
        Task<object> GetTopUsersbyReports();
        Task<object> GetSummaryReportsBarChart_1Caching();
        Task<object> GetSummaryReportsPieChart_2Caching();
        Task<object> GetActionPlanChartDonutChart();
        Task<object> GetActionPlanChartBarChart();
        Task<object> GetActionPlanChartLineChart();
    }
}
