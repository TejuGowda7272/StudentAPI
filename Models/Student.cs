using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace StudentAPI.Models
{
    public class Student
    {
        [Key, JsonPropertyName("id")]
        public int StudentId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}

