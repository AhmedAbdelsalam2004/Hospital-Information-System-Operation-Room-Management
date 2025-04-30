using System;
using System.Collections.Generic;

namespace operationRoom.Models;

public partial class Doctorfamily
{
    public int? Fid { get; set; }

    public int? Did { get; set; }

    public string? Relation { get; set; }

    public virtual Doctor? DidNavigation { get; set; }

    public virtual Family? FidNavigation { get; set; }
}
