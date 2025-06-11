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

   public GenericReturnDTO AddCompanyProfile(CompanyProfileDTO companyProfile)
{
    GenericReturnDTO result = new GenericReturnDTO
    {
        Success = false
    };

    // Check if company already exists
    var existingCompany = _unitOfWork.CompanyProfileRepository
        .GetFirstOrDefault(c => c.Name.ToLower().Trim() == companyProfile.Name.ToLower().Trim());

    if (existingCompany != null)
    {
        result.Message = "Company already exists";
        return result;
    }

    // Create new company entity
    CompanyProfile company = new CompanyProfile
    {
        Name = companyProfile.Name,
        CompanyWebsite = companyProfile.CompanyWebsite,
        Description = companyProfile.Description,
        Location = companyProfile.Location
    };

    // Add to DB and save
    _unitOfWork.CompanyProfileRepository.Add(company);
    // _unitOfWork.Save();

    result.Success = true;
    result.Message = "Company profile added successfully";
    result.Data = company.Id; // Assuming you have this in your ViewModel

    return result;
}

}
