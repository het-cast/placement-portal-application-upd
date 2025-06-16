using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IDashboardService
{
    int GetActiveJobListingCount(string dateSelect);

    StudentDashboardDTO GetStudentDashboardDetails(string dateSelect);

    int GetStudentCount(string dateSelect);

    int GetApplicationsCount(string dateSelect);

    int GetCompaniesCount(string dateSelect);

    TPODashboardDTO GetTPODashboardDetails(string dateSelect);

    int GetUpcomingJobRoles();

}
