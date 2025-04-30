using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Doctorsphonenumber
{
    public int? Did { get; set; }

    public string? Number { get; set; }

    public virtual Doctor? DidNavigation { get; set; }
}
