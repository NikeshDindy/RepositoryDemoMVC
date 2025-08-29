using System.ComponentModel.DataAnnotations;

namespace RepoDemo.Models
{
    public class Enrollment
    {
        [Key]
        public int Enrollid { get; set; }
        public string Grade { get; set; } = string.Empty;

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }

    }
}
