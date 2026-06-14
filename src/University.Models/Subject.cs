using System.Collections.Generic;

namespace University.Models
{
    public class Subject
    {
        public long SubjectId { get; set; } = 0;

        public string Name { get; set; } = string.Empty;

        public string Semester { get; set; } = string.Empty;

        public string Lecturer { get; set; } = string.Empty;

        public string CourseCode { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Instructor { get; set; } = string.Empty;

        public string Schedule { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Credits { get; set; } = 0;

        public string Department { get; set; } = string.Empty;

        public string Prerequisites { get; set; } = string.Empty;

        public bool IsSelected { get; set; } = false;

        public virtual ICollection<Student>? Students { get; set; } = new List<Student>();

        public virtual ICollection<Book>? Books { get; set; } = new List<Book>();
    }
}
