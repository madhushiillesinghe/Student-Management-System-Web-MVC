using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication_MVC.Models
{
    public class Exam
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        [StringLength(100)]
        public string Subject { get; set; }

        [Range(0, 100, ErrorMessage = "Score must be between 0 and 100")]
        public int Score { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        // Navigation property (not stored in DB, used for display)
        public string StudentName { get; set; }
    }
}