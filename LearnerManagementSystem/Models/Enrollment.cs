using LearnerManagementSystem.Models;
using System.Diagnostics;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public string Status { get; set; } // Enrolled, Completed, Dropped

    // Navigation properties
    public virtual Student Student { get; set; }
    public virtual Course Course { get; set; }
    public virtual ICollection<Grade> Grades { get; set; }
}
