namespace PlacementPortal.BLL.IRepository;

public interface IUnitOfWork
{
    ICompanyProfileRepository CompanyProfileRepository { get ; }

    IAuthenticationRepository AuthenticationRepository { get ; }
}
