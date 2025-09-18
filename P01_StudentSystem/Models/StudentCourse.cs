using Microsoft.EntityFrameworkCore;

namespace P01_StudentSystem.Models
{
    
    public class StudentCourse
    {

        public int CourseId { get; set; }
        // relationShip
        public Course Course { get; set; }
        public int StudentId { get; set; }
        // relationShip
        public Student Student { get; set; }
    }
}
