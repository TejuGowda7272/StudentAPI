using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        public int Credits { get; set; }

        // Navigation
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
