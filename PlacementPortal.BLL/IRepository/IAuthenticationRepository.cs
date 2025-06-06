using PlacementPortal.DAL.Models;

namespace PlacementPortal.BLL.IRepository;

public interface IAuthenticationRepository : IGenericRepository<UserAccount>
{
    // UserAccount GetUserByEmail(string email);
}
