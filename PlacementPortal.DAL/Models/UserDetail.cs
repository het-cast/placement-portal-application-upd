using System;
using System.Collections.Generic;

namespace PlacementPortal.DAL.Models;

public partial class UserDetail
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string LastName { get; set; } = null!;

    public int DepartmentId { get; set; }

    public int? Designation { get; set; }

    public long Phone { get; set; }

    public string? Photo { get; set; }

    public string Gender { get; set; } = null!;

    public string? Address { get; set; }

    public int StateId { get; set; }

    public int CityId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public virtual City City { get; set; } = null!;

    public virtual Department Department { get; set; } = null!;

    public virtual State State { get; set; } = null!;

    public virtual UserAccount User { get; set; } = null!;
}
