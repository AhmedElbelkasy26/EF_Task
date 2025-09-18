namespace P01_StudentSystem.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Price { get; set; }

        // relationShip
        public List<StudentCourse> StudentCourses { get; set; }

        public List<Resource> Resources { get; set; }

        public List<HomeWork> HomeWorks { get; set; }
    }
}
