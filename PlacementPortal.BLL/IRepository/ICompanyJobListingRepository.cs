using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IRepository;

public interface ICompanyJobListingRepository : IGenericRepository<CompanyJobListing>
{
    Task<(int TotalCount, List<CompanyJobListing> Items)> GetFilteredJobListings(
    int companyId,
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters);

}
