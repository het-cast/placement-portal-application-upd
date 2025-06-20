using Microsoft.AspNetCore.Http;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.BLL.Services;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class GlobalService : IGlobalService
{

    private readonly IHttpContextAccessor _httpContextAccessor;

    private readonly IJWTService _jWTService;

    private readonly IUnitOfWork _unitOfWork;

    public GlobalService(IHttpContextAccessor httpContextAccessor, IJWTService jWTService, IUnitOfWork unitOfWork)
    {
        _httpContextAccessor = httpContextAccessor;
        _jWTService = jWTService;
        _unitOfWork = unitOfWork;
    }

    public TokenDataDTO GetTokenData()
    {
        string token = _httpContextAccessor.HttpContext!.Request.Cookies["AuthToken"];

        (string email, string role) = _jWTService.ValidateToken(token!);

        TokenDataDTO tokenData = new()
        {
            Email = email,
            Role = role
        };

        return tokenData;
    }

    public async Task<bool> IsStudentRegistrationComplete()
    {
        TokenDataDTO tokenData = GetTokenData();

        StudentDetail? studentAcademic = await _unitOfWork.StudentDetailRepository.GetFirstOrDefault(x => x.Student.Email == tokenData.Email);

        UserDetail? userDetails = await _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email == tokenData.Email);

        bool isStudentRegistrationComplete = userDetails != null && studentAcademic != null;

        return isStudentRegistrationComplete;
    }

    public async Task<bool> IsEverythingSubmittedByStudent()
    {
        TokenDataDTO tokenData = GetTokenData();

        StudentDetail? studentAcademic = await _unitOfWork.StudentDetailRepository.GetFirstOrDefault(x => x.Student.Email == tokenData.Email);

        UserDetail? userDetails = await _unitOfWork.UserDetailsRepository.GetFirstOrDefault(ud => ud.User.Email == tokenData.Email);

        Resume? resume = await _unitOfWork.ResumeRepository.GetFirstOrDefault(r => r.Student.Email == tokenData.Email);

        bool isEverythingReady = userDetails != null && studentAcademic != null && resume != null;

        return isEverythingReady;
    }

}
