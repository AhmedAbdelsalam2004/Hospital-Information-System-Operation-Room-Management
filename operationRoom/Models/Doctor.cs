using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Doctor
{
    public int Id { get; set; }

    public int? Salary { get; set; }

    public int? Supervisorid { get; set; }

    public virtual ICollection<Department> Departments { get; set; } = new List<Department>();

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<Doctor> InverseSupervisor { get; set; } = new List<Doctor>();

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();

    public virtual Doctor? Supervisor { get; set; }
}
