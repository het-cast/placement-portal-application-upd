namespace PlacementPortal.BLL.IRepository;

public interface IUnitOfWork
{
    ICompanyProfileRepository CompanyProfileRepository { get ; }

    IAuthenticationRepository AuthenticationRepository { get ; }

    IUserDetailsRepository UserDetailsRepository { get ; }

    IDepartmentRepository DepartmentRepository { get ; }

    IStudentDetailRepository StudentDetailRepository { get ; }

    // ICompanyProfileRepository CompanyProfileRepository { get ; }
}
