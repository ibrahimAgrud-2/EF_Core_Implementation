using System;
using System.Collections.Generic;

namespace TrainingCenter.Entities;

public partial class Instructor
{
    public int InstructorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateOnly HireDate { get; set; }

    public decimal Salary { get; set; }

    public int? ManagerId { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();



    //bir manager’in doğrudan yönettiği kişileri tutar. Üst yöneticileri tutmaz
    public virtual ICollection<Instructor> InverseManager { get; set; } = new List<Instructor>();

    //Manager → bir eğitmenin yöneticisi(tek nesne, Instructor?) bu yüzden onu bu değişkende tutaruz
    //yani bir öğretmenin müdürü kim diye buradan ulaşırız
    public virtual Instructor? Manager { get; set; }
}
