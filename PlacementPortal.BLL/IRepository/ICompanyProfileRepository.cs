using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IRepository;

public interface ICompanyProfileRepository : IGenericRepository<CompanyProfile>
{
    Task<(int TotalCount, List<CompanyProfile> Items)> GetFilteredCompanyProfiles(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters);
}
