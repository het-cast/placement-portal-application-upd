using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL.IService;

public interface IJWTService
{
  string GenerateJwtToken(string email, string role, int? expiryMinutes = null);

  (string, string) ValidateToken(string token);

  TokenDataDTO GetTokenData();
}
