using System;
using System.Collections.Generic;

namespace COMP3920_G3_Project10.Models;

public partial class Instructor
{
    public string InstructorId { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
