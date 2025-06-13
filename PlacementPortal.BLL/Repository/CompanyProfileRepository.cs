using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Repository;

public class CompanyProfileRepository : GenericRepository<CompanyProfile>, ICompanyProfileRepository
{
    private readonly PlacementPortalDbContext _context;

    public CompanyProfileRepository(PlacementPortalDbContext placementPortalDbContext) : base(placementPortalDbContext)
    {
        _context = placementPortalDbContext;
    }

    public (int TotalCount, List<CompanyProfile> Items) GetFilteredCompanyProfiles(
    int currentPage,
    int pageSize,
    string searchFilter,
    string sortColumn,
    string sortOrder,
    JobFiltersDTO jobFilters)
    {
        var query = _context.CompanyProfiles
                            .Where(c => !c.IsDeleted ?? true)
                            .Join(_context.CompanyJobListings,
                                            company => company.Id,
                                            job => job.CompanyId,
                                            (company, job) => new { Company = company, Job = job });

        // Apply job filters
        if (!string.IsNullOrEmpty(jobFilters.JobDomain))
            query = query.Where(x => x.Job.JobDomain == jobFilters.JobDomain);

        if (jobFilters.MinCgpaRequired > 0)
            query = query.Where(x => x.Job.MinCgpaRequired >= jobFilters.MinCgpaRequired);

        if (jobFilters.MaxBacklogsAllowed >= 0)
            query = query.Where(x => x.Job.MaxBacklogsAllowed <= jobFilters.MaxBacklogsAllowed);

        if (jobFilters.MinPackage > 0)
            query = query.Where(x => x.Job.MinimumSalary >= jobFilters.MinPackage);

        if (jobFilters.MaxPackage > 0)
            query = query.Where(x => x.Job.MaximumSalary <= jobFilters.MaxPackage);

        // Apply search filter
        if (!string.IsNullOrEmpty(searchFilter))
        {
            var keyword = searchFilter.ToLower();
            query = query.Where(x =>
                x.Company.Name.ToLower().Contains(keyword) ||
                x.Company.Location.ToLower().Contains(keyword));
        }

        // Select only unique companies
        var companiesQuery = query
            .Select(x => x.Company)
            .Distinct();

        // Sorting
        companiesQuery = sortColumn?.ToLower() switch
        {
            "name" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Name)
                : companiesQuery.OrderBy(c => c.Name),

            "location" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Location)
                : companiesQuery.OrderBy(c => c.Location),

            "createdat" => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.CreatedAt)
                : companiesQuery.OrderBy(c => c.CreatedAt),

            _ => sortOrder == "desc"
                ? companiesQuery.OrderByDescending(c => c.Id)
                : companiesQuery.OrderBy(c => c.Id),
        };

        int totalCount = companiesQuery.Count();

        var companies = companiesQuery
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (totalCount, companies);
    }

}
