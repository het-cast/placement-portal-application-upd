using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class CompanyService : ICompanyService
{   
    private readonly IUnitOfWork _unitOfWork;

    public CompanyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

    }

    // public OperationStatusViewModel AddCompanyProfile(CompanyProfileDTO companyProfile){
    //     OperationStatusViewModel result = new OperationStatusViewModel();
    //     result.Success = false;

    //     var existingCompany = _unitOfWork.CompanyProfileRepository.GetFirstOrDefault(c => c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim());

    //     if(existingCompany != null){
    //         result.Message = "Company already exists";
    //         return result;
    //     }

    //     CompanyProfile company = new CompanyProfile{
    //         CompanyWebsite = companyProfile.CompanyWebsite,
    //         Description = companyProfile.Description,
    //         Location = companyProfile.Location,

    //     }
        


    // }
}
