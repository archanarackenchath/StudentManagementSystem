using System;
using System.Collections.Generic;

namespace StudentDbApi.Models;

public partial class TblStudent
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly Dob { get; set; }

    public string Email { get; set; } = null!;

    public string? Course { get; set; }
}
