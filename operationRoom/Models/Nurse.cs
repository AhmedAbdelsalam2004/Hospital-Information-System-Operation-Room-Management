using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Nurse
{
    public int Id { get; set; }

    public string Ssn { get; set; } = null!;

    public string Fname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public DateOnly? Birthdate { get; set; }

    public int? Salary { get; set; }

    public char? Gender { get; set; }

    public string? Address { get; set; }

    public char? Status { get; set; }

    public virtual Nursedepartment? Nursedepartment { get; set; }

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
