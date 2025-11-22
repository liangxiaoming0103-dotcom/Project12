using System;
using System.Collections.Generic;

namespace COMP3920_G3_Project10.Models;

public partial class Registration
{
    public string RegistrationId { get; set; } = null!;

    public string StudentId { get; set; } = null!;

    public string CourseId { get; set; } = null!;

    public string Semester { get; set; } = null!;

    public int FinalGrade { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
