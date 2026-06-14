using System.Collections.Generic;

namespace University.Models
{
    public class Book
    {
        public long BookId { get; set; } = 0;

        public string ISBN { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Publisher { get; set; } = string.Empty;

        public int PublicationYear { get; set; } = 0;

        public string Description { get; set; } = string.Empty;

        public bool IsSelected { get; set; } = false;

        public virtual ICollection<Subject>? Subjects { get; set; } = new List<Subject>();
    }
}
