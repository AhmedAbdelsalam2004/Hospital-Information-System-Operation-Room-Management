using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Family
{
    public int Id { get; set; }

    public string Fname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public char? Gender { get; set; }
}
