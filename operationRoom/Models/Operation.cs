using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Operation
{
    public int Id { get; set; }

    public int? Oproom { get; set; }

    public string? Opname { get; set; }

    public int? Did { get; set; }

    public int? Nid { get; set; }

    public int? Pid { get; set; }

    public int? Mdid { get; set; }

    public int? Cost { get; set; }

    public int? Duration { get; set; }

    public string? Severity { get; set; }

    public DateOnly? Opdate { get; set; }

    public TimeOnly? Optime { get; set; }

    public virtual Doctor? DidNavigation { get; set; }

    public virtual Medicaldevice? Md { get; set; }

    public virtual Nurse? NidNavigation { get; set; }

    public virtual Operationroom? OproomNavigation { get; set; }

    public virtual Patient? PidNavigation { get; set; }
}
