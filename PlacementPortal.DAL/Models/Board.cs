using System;
using System.Collections.Generic;

namespace PlacementPortal.DAL.Models;

public partial class Board
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public virtual ICollection<StudentDetail> StudentDetailHscBoardNavigations { get; } = new List<StudentDetail>();

    public virtual ICollection<StudentDetail> StudentDetailSscBoardNavigations { get; } = new List<StudentDetail>();
}
