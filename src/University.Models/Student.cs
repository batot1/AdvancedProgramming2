using System;
using System.Collections.Generic;

namespace University.Models
{
    public class Student
    {
        public long StudentId { get; set; } = 0;

        public string Name { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PESEL { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; } = null;

        public string Gender { get; set; } = string.Empty;

        public string PlaceOfBirth { get; set; } = string.Empty;

        public string PlaceOfResidence { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsSelected { get; set; } = false;

        public virtual ICollection<Subject>? Subjects { get; set; } = new List<Subject>();
    }
}
