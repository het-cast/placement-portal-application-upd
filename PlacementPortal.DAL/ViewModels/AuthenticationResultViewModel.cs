namespace PlacementPortal.DAL.ViewModels;

public class AuthenticationResultViewModel
{
  public bool Success { get ; set ;}

  public required string Message { get ; set ; }

  public required string Token { get ; set ; }

  public required string Role { get ; set ;}

  public required string Email { get ; set ; }

}
