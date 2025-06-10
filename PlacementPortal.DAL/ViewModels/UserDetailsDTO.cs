namespace PlacementPortal.DAL.ViewModels;

public class UserDetailsDTO
{
    public string FirstName { get; set; } = null!;

    public string MiddleName { get; set; }

    public string LastName { get; set; } = null!;

    // public int DepartmentId { get; set; }
    public long Phone { get; set; } 

    public string Email { get ; set; } = null!;

    public string Address { get ; set ; }
}
