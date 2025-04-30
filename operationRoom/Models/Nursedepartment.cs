using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Nursedepartment
{
    public int? Dnumber { get; set; }

    public int Nid { get; set; }

    public DateOnly? Startworkingdate { get; set; }

    public virtual Department? DnumberNavigation { get; set; }

    public virtual Nurse NidNavigation { get; set; } = null!;
}
