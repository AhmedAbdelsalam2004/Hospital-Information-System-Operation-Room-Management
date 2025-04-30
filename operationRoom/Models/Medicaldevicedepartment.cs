using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Medicaldevicedepartment
{
    public int? Dnumber { get; set; }

    public int Mdid { get; set; }

    public virtual Department? DnumberNavigation { get; set; }

    public virtual Medicaldevice Md { get; set; } = null!;
}
