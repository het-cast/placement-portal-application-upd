using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.Models;

namespace PlacementPortal.BLL.Repository;

public class AuthenticateRepository : GenericRepository<UserAccount>, IAuthenticationRepository
{
    private readonly PlacementPortalDbContext _context;

    public AuthenticateRepository(PlacementPortalDbContext context) : base(context)
    {
        _context = context;
    }

}
