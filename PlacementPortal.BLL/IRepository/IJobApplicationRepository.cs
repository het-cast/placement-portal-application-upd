using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IRepository;

public interface IJobApplicationRepository : IGenericRepository<JobApplication>
{
    Task<(int TotalCount, List<JobApplication> Items)> GetStudentApplicationsPaginated(
    int studentId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder);

    Task<(int TotalCount, List<JobApplication> Items)> GetApplicationsForTpoPaginated(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder);

}
