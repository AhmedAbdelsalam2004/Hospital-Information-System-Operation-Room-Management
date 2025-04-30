using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Patient
{
    public int Id { get; set; }

    public string? Chroincdiseases { get; set; }

    public string Bloodgroup { get; set; } = null!;

    public bool Insurance { get; set; }

    public bool Smoker { get; set; }

    public virtual User IdNavigation { get; set; } = null!;

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
