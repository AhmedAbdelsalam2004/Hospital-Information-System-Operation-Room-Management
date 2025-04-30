using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Doctordepartment
{
    public int? Dnumber { get; set; }

    public int Did { get; set; }

    public DateOnly? Startworkingdate { get; set; }

    public virtual Doctor DidNavigation { get; set; } = null!;

    public virtual Department? DnumberNavigation { get; set; }
}
