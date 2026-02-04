public class Course
{
    public int Id { get; set; }
    public string CourseCode { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public int Credits { get; set; }
    public string Department { get; set; }
    public int Semester { get; set; }
    public bool IsActive { get; set; }
  

    public virtual ICollection<Enrollment> Enrollments { get; set; }
}