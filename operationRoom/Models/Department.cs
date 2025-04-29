using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Department
{
    public int Departmentnumber { get; set; }

    public string Departmentname { get; set; } = null!;

    public int Departmentmangerid { get; set; }

    public virtual Doctor Departmentmanger { get; set; } = null!;

    public virtual ICollection<Medicaldevicedepartment> Medicaldevicedepartments { get; set; } = new List<Medicaldevicedepartment>();

    public virtual ICollection<Nursedepartment> Nursedepartments { get; set; } = new List<Nursedepartment>();
}
