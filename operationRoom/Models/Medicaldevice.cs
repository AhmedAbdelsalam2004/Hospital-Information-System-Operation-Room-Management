using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Medicaldevice
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Model { get; set; }

    public DateOnly? Purchasedate { get; set; }

    public string? Purchaseprice { get; set; }

    public string? Maintenanceperiod { get; set; }

    public int? Number { get; set; }

    public string? Company { get; set; }

    public int? Powerconsumption { get; set; }

    public virtual Medicaldevicedepartment? Medicaldevicedepartment { get; set; }

    public virtual Medicaldeviceoperationroom? Medicaldeviceoperationroom { get; set; }

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
