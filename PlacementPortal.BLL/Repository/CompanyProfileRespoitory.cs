using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;

namespace PlacementPortal.BLL.Repository;

public class CompanyProfileRespoitory : GenericRepository<CompanyProfile>, ICompanyProfileRepository
{
    public CompanyProfileRespoitory(PlacementPortalDbContext placementPortalDbContext) : base(placementPortalDbContext)
    {
    }

}
