using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace operationRoom.Models;

public partial class User 
{
    public int Id { get; set; }

    public string Fname { get; set; } = null!;

    public string Lname { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Ssn { get; set; }

    public string Password { get; set; } = null!;

    public char? Status { get; set; }

    public DateOnly? Birthdate { get; set; }

    public char Gender { get; set; }

    public string? Address { get; set; }

    public string Usertype { get; set; } = null!;

    public virtual Doctor? Doctor { get; set; }

    public virtual User IdNavigation { get; set; } = null!;

    public virtual User? InverseIdNavigation { get; set; }

    public virtual Patient? Patient { get; set; }
}
