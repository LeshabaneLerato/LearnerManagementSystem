// Models/Student.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LearnerManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Display(Name = "Student ID")]
        [Required]
        public string StudentId { get; set; }

        [Display(Name = "First Name")]
        [Required]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        [Required]
        public string LastName { get; set; }

        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        public string Address { get; set; }

        [Display(Name = "Enrollment Date")]
        [DataType(DataType.Date)]
        public DateTime? EnrollmentDate { get; set; }

        public string Status { get; set; } = "Active";

        // Navigation properties - exclude from model validation
        [ValidateNever]
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        [ValidateNever]
        public virtual ICollection<Grade> Grades { get; set; }
    }
}
