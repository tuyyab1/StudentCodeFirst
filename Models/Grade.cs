namespace StudentCodeFirst.Models
{
    // Code-First: this class becomes the Grades table
    public class Grade
    {
        public int GradeId { get; set; }
        public string GradeName { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
