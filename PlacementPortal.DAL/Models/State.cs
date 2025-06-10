using System;
using System.Collections.Generic;

namespace PlacementPortal.DAL.Models;

public partial class State
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<City> Cities { get; } = new List<City>();

    public virtual ICollection<UserDetail> UserDetails { get; } = new List<UserDetail>();
}
