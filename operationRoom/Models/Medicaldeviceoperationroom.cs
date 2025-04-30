using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Medicaldeviceoperationroom
{
    public int? Orid { get; set; }

    public int Mdid { get; set; }

    public virtual Medicaldevice Md { get; set; } = null!;

    public virtual Operationroom? Or { get; set; }
}
