using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using University.Models;

namespace University.Data
{
    public class UniversityContext : DbContext
    {
        public UniversityContext()
        {
        }

        public UniversityContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; } = null!;

        public DbSet<Subject> Subjects { get; set; } = null!;

        public DbSet<Animal> Animals { get; set; } = null!;

        public DbSet<Book> Books { get; set; } = null!;

        public DbSet<FacultyMember> FacultyMembers { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseInMemoryDatabase("UniversityDb");
                optionsBuilder.UseLazyLoadingProxies();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().Ignore(s => s.IsSelected);
            modelBuilder.Entity<Subject>().Ignore(s => s.IsSelected);
            modelBuilder.Entity<Book>().Ignore(b => b.IsSelected);

            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Books)
                .WithMany(b => b.Subjects);

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Wieńczysław",
                    LastName = "Nowakowicz",
                    PESEL = "PESEL1",
                    BirthDate = new DateTime(1987, 05, 22),
                    Gender = "Male",
                    PlaceOfBirth = "Warszawa",
                    PlaceOfResidence = "Warszawa",
                    Address = "Akademicka 1",
                    PostalCode = "00-001",
                    Country = "Poland",
                    PhoneNumber = "500100100",
                    Email = "w.nowakowicz@example.com"
                },
                new Student
                {
                    StudentId = 2,
                    Name = "Stanisław",
                    LastName = "Nowakowicz",
                    PESEL = "PESEL2",
                    BirthDate = new DateTime(2019, 06, 25),
                    Gender = "Male",
                    PlaceOfBirth = "Kraków",
                    PlaceOfResidence = "Kraków",
                    Address = "Studencka 2",
                    PostalCode = "30-001",
                    Country = "Poland",
                    PhoneNumber = "500200200",
                    Email = "s.nowakowicz@example.com"
                },
                new Student
                {
                    StudentId = 3,
                    Name = "Eugenia",
                    LastName = "Nowakowicz",
                    PESEL = "PESEL3",
                    BirthDate = new DateTime(2021, 06, 08),
                    Gender = "Female",
                    PlaceOfBirth = "Katowice",
                    PlaceOfResidence = "Katowice",
                    Address = "Uniwersytecka 3",
                    PostalCode = "40-001",
                    Country = "Poland",
                    PhoneNumber = "500300300",
                    Email = "e.nowakowicz@example.com"
                });

            modelBuilder.Entity<Subject>().HasData(
                new Subject
                {
                    SubjectId = 1,
                    Name = "Matematyka",
                    Semester = "1",
                    Lecturer = "Michalina Warszawa",
                    CourseCode = "MATH-101",
                    Title = "Mathematics",
                    Instructor = "Michalina Warszawa",
                    Schedule = "Monday 08:00-10:00",
                    Description = "Basic university mathematics course.",
                    Credits = 5,
                    Department = "Mathematics",
                    Prerequisites = "None"
                },
                new Subject
                {
                    SubjectId = 2,
                    Name = "Biologia",
                    Semester = "2",
                    Lecturer = "Halina Katowice",
                    CourseCode = "BIO-201",
                    Title = "Biology",
                    Instructor = "Halina Katowice",
                    Schedule = "Wednesday 10:00-12:00",
                    Description = "Introduction to biology.",
                    Credits = 4,
                    Department = "Biology",
                    Prerequisites = "None"
                },
                new Subject
                {
                    SubjectId = 3,
                    Name = "Chemia",
                    Semester = "3",
                    Lecturer = "Jan Nowak",
                    CourseCode = "CHEM-301",
                    Title = "Chemistry",
                    Instructor = "Jan Nowak",
                    Schedule = "Friday 12:00-14:00",
                    Description = "General chemistry course.",
                    Credits = 6,
                    Department = "Chemistry",
                    Prerequisites = "Basic mathematics"
                });

            modelBuilder.Entity<Animal>().HasData(
                new Animal { AnimalId = 1, Species = "Dog", Name = "Buddy", Age = 3 },
                new Animal { AnimalId = 2, Species = "Cat", Name = "Whiskers", Age = 2 },
                new Animal { AnimalId = 3, Species = "Parrot", Name = "Polly", Age = 5 },
                new Animal { AnimalId = 4, Species = "Rabbit", Name = "Thumper", Age = 1 },
                new Animal { AnimalId = 5, Species = "Hamster", Name = "Nibbles", Age = 1 });

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    BookId = 1,
                    ISBN = "978-0132350884",
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Publisher = "Prentice Hall",
                    PublicationYear = 2008,
                    Description = "Software engineering book."
                },
                new Book
                {
                    BookId = 2,
                    ISBN = "978-0321125217",
                    Title = "Domain-Driven Design",
                    Author = "Eric Evans",
                    Publisher = "Addison-Wesley",
                    PublicationYear = 2003,
                    Description = "Software architecture book."
                },
                new Book
                {
                    BookId = 3,
                    ISBN = "978-0131103627",
                    Title = "The C Programming Language",
                    Author = "Brian W. Kernighan, Dennis M. Ritchie",
                    Publisher = "Prentice Hall",
                    PublicationYear = 1988,
                    Description = "Programming language book."
                });

            modelBuilder.Entity<FacultyMember>().HasData(
                new FacultyMember
                {
                    FacultyMemberId = 1,
                    FirstName = "Anna",
                    LastName = "Kowalska",
                    AcademicTitle = "PhD",
                    Department = "Mathematics",
                    Email = "anna.kowalska@example.com",
                    PhoneNumber = "600100100",
                    OfficeRoom = "A101"
                },
                new FacultyMember
                {
                    FacultyMemberId = 2,
                    FirstName = "Piotr",
                    LastName = "Zieliński",
                    AcademicTitle = "Professor",
                    Department = "Computer Science",
                    Email = "piotr.zielinski@example.com",
                    PhoneNumber = "600200200",
                    OfficeRoom = "B202"
                });
        }

        public void SaveData(string filePath)
        {
            var data = new
            {
                Students = Students.ToList(),
                Subjects = Subjects.ToList(),
                Animals = Animals.ToList(),
                Books = Books.ToList(),
                FacultyMembers = FacultyMembers.ToList()
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve
            };

            var jsonData = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, jsonData);
        }

        public void LoadData(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            var jsonData = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<UniversityData>(jsonData, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve
            });

            if (data != null)
            {
                Students.AddRange(data.Students);
                Subjects.AddRange(data.Subjects);
                Animals.AddRange(data.Animals);
                Books.AddRange(data.Books);
                FacultyMembers.AddRange(data.FacultyMembers);
                SaveChanges();
            }
        }

        private class UniversityData
        {
            public List<Student> Students { get; set; } = new List<Student>();

            public List<Subject> Subjects { get; set; } = new List<Subject>();

            public List<Animal> Animals { get; set; } = new List<Animal>();

            public List<Book> Books { get; set; } = new List<Book>();

            public List<FacultyMember> FacultyMembers { get; set; } = new List<FacultyMember>();
        }
    }
}
