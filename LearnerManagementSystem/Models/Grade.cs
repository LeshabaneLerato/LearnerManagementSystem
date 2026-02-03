public class Grade
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public string AssessmentType { get; set; } // Exam, Assignment, Project
    public decimal Score { get; set; }
    public decimal MaxScore { get; set; }
    public decimal Percentage { get; set; }
    public DateTime AssessmentDate { get; set; }
    public string GradeLetter { get; set; } // A, B, C, etc.

    public virtual Enrollment Enrollment { get; set; }
}