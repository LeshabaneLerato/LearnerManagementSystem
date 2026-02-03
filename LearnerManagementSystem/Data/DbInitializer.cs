// Data/DbInitializer.cs
using LearnerManagementSystem.Models;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Students.Any())
        {
            var students = new Student[]
            {
                new Student{StudentId="S001", FirstName="John", LastName="Doe", Email="john@school.com", EnrollmentDate=DateTime.Parse("2023-09-01"), Status="Active"},
                new Student{StudentId="S002", FirstName="Jane", LastName="Smith", Email="jane@school.com", EnrollmentDate=DateTime.Parse("2023-09-01"), Status="Active"}
            };
            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
}