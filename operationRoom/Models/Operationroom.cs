using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Operationroom
{
    public int Number { get; set; }

    public virtual ICollection<Medicaldeviceoperationroom> Medicaldeviceoperationrooms { get; set; } = new List<Medicaldeviceoperationroom>();

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
