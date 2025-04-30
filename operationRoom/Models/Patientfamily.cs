using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Patientfamily
{
    public int? Fid { get; set; }

    public int? Pid { get; set; }

    public string? Relation { get; set; }

    public virtual Family? FidNavigation { get; set; }

    public virtual Patient? PidNavigation { get; set; }
}
