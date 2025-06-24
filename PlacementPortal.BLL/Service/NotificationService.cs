using System.Buffers;
using Microsoft.AspNetCore.SignalR;
using PlacementPortal.BLL.Constants;
using PlacementPortal.BLL.Enums;
using PlacementPortal.BLL.Hubs;
using PlacementPortal.BLL.IRepository;
using PlacementPortal.BLL.IService;
using PlacementPortal.DAL.Models;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.Service;

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    private readonly IUnitOfWork _unitOfWork;

    private readonly IGlobalService _globalService;

    public NotificationService(IHubContext<NotificationHub> hubContext, IUnitOfWork unitOfWork, IGlobalService globalService)
    {
        _hubContext = hubContext;
        _unitOfWork = unitOfWork;
        _globalService = globalService;
    }

    public async Task<List<UserAccountDTO>> GetStudentsList()
    {
        (int totalCount, List<UserAccountDTO> studentsList) = await _unitOfWork.AuthenticationRepository
                                                                                .GetListAllDTOs(ua => ua.RoleId == (int)RoleEnum.Student,
                                                                                    ua => new UserAccountDTO
                                                                                    {
                                                                                        Email = ua.Email,
                                                                                        Id = ua.Id,
                                                                                        RoleId = ua.RoleId
                                                                                    }
                                                                                );
        return studentsList;
    }

    public async Task<OperationStatusDTO> SaveNotificationForSpecificUser(int userId, string message)
    {
        OperationStatusDTO result = new();

        Notification notification = new()
        {
            IsRead = false,
            Message = message,
            UserId = userId,
        };

        GenericReturnDTO addResult = await _unitOfWork.NotificationRepository.Add(notification);
        await _unitOfWork.SaveChangesAsync();

        result.Success = Consts.GeneralConst.StatusSuccess;
        result.Message = Consts.AddedMessage(Consts.EntityConst.Notfication);

        await NotifyUserAsync(userId.ToString(), message);

        return result;
    }

    public async Task<OperationStatusDTO> SaveNotificationAsyncsForAllStudents(string message)
    {
        OperationStatusDTO result = new();

        List<UserAccountDTO> students = await GetStudentsList();

        List<Notification> notifications = new();

        foreach (var student in students)
        {
            Notification notification = new()
            {
                IsRead = false,
                Message = message,
                UserId = student.Id,
            };

            notifications.Add(notification);
        }

        await _unitOfWork.NotificationRepository.AddRange(notifications);
        result.Success = true;
        result.Message = Consts.AddedMessage(Consts.EntityConst.Notfication);
        return result;
        // In this above thing, Save changes is in Repository Method Itself

    }


    public async Task NotifyUserAsync(string userId, string message)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveNotification", message, userId);
    }

    public async Task NotifyRoleAsync(string role, string message)
    {
        List<UserAccount> users = await _unitOfWork.AuthenticationRepository.GetList(u => u.RoleId == (int)Enum.Parse(typeof(RoleEnum), role));

        foreach (var user in users)
        {
            await NotifyUserAsync(user.Email, message);
        }
    }

    public async Task<List<NotificationDTO>> RetrieveNotificationsForCurrentUser()
    {
        try
        {
            TokenDataDTO tokenData = _globalService.GetTokenData();
            (int totalCount, List<NotificationDTO> notifications) = await _unitOfWork.NotificationRepository
                                                             .GetListAllDTOs(
                                                                n => n.IsRead == false && n.UserId == tokenData.UserId,
                                                                n => new NotificationDTO
                                                                {
                                                                    CreatedAt = n.CreatedAt ?? DateTime.Now,
                                                                    Message = n.Message,
                                                                    IsRead = n.IsRead ?? false
                                                                }
                                                                );

            return notifications;
        }
        catch (Exception)
        {
            return new List<NotificationDTO>();
        }
    }

}
