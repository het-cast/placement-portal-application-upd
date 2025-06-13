using PlacementPortal.BLL.IRepository;
using PlacementPortal.DAL.Data;

namespace PlacementPortal.BLL.Repository;

public class UnitOfWork : IUnitOfWork
{
    PlacementPortalDbContext _context;

    public UnitOfWork(PlacementPortalDbContext context)
    {
        _context = context;
    }

                                                                    
    public ICompanyProfileRepository CompanyProfileRepository=> new CompanyProfileRepository(_context);

    public IAuthenticationRepository AuthenticationRepository => new AuthenticateRepository(_context);

    public IUserDetailsRepository UserDetailsRepository => new UserDetailsRepository(_context);

    public IDepartmentRepository DepartmentRepository => new DepartmentRepository(_context);

    public IStudentDetailRepository StudentDetailRepository => new StudentDetailRepository(_context);

    public ICompanyJobListingRepository CompanyJobListingRepository => new CompanyJobListingRepository(_context);

    public IResumeRepository ResumeRepository => new ResumeRepository(_context);

    public IJobApplicationRepository JobApplicationRepository => new JobApplicationRepository(_context);
    

}
