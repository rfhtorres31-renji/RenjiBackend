using System.Threading.Tasks;
using System.Collections.Generic;
using renjibackend.Models;

namespace renjibackend.Interfaces
{   
    // For database communication
    public interface ICacheRepo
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


    // For Incident Reports Caching
    public interface ICacheIncidentReports
    {
        Task<object> GetIncidentReportsListCaching();
        Task<object> GetSummaryReportsBarChart_1Caching();
        Task<object> GetSummaryReportsPieChart_2Caching();
        Task<object> GetTopIncidentReportsByUsers();
        Task<object> GetTopUsersbyReports();
    }

    // For Action Plan Caching
    public interface ICacheActionPlan
    {
        Task<object> GetActionPlanChartDonutChart();
        Task<object> GetActionPlanChartBarChart();
        Task<object> GetActionPlanChartLineChart();
    }




}
