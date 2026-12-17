using System;
using System.Collections.Generic;

namespace TrainingCenter.Entities;


//partial sınıf, bu course sınıfın aynı namespace altında başka yerde de olmasını saplar
public partial class Course
{
    //ID
    public int CourseId { get; set; }

    //null! demek not null yani null olamaz
    public string Title { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string Level { get; set; } = null!;

    public int DurationHours { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public string Status { get; set; } = null!;

    public int InstructorId { get; set; }


    //navigation properties
    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual Instructor Instructor { get; set; } = null!;
}
