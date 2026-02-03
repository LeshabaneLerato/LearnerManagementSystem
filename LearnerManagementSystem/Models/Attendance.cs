using LearnerManagementSystem.Models;

public class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } // Present, Absent, Late, Excused

    public virtual Student Student { get; set; }
    public virtual Course Course { get; set; }
}