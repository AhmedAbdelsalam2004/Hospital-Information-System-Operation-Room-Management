using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Patientphonenumber
{
    public int? Pid { get; set; }

    public string? Number { get; set; }

    public virtual Patient? PidNavigation { get; set; }
}
