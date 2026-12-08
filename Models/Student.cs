using System.ComponentModel.DataAnnotations.Schema;

namespace StudentCodeFirst.Models
{
    // Code-First: this class becomes the Students table
    public class Student
    {
        public int StudentID { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime? DateOfBirth { get; set; }
        public byte[]? Photo { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Height { get; set; }

        public float Weight { get; set; }

        public int? GradeId { get; set; }
        public Grade? Grade { get; set; }
    }
}
