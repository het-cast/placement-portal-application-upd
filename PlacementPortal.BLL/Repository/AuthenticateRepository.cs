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

    // public UserAccount GetUserByEmail(string email){
    //     return _context.UserAccounts.Where(u => email.ToLower().Trim() == u.Email.ToLower().Trim()).FirstOrDefault();
    // }

}
