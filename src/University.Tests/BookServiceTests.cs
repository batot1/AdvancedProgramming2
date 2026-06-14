using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;
using University.Data;
using University.Interfaces;
using University.Models;
using University.Services;

namespace University.Tests;

[TestClass]
public class BookServiceTests
{
    private static UniversityContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<UniversityContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new UniversityContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        return context;
    }

    [TestMethod]
    public void AddBook_ShouldAddBookToDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var bookService = new BookService(context, dialogService.Object);

        string isbn = "978-0000000001";
        string title = "Test Driven Development";
        string author = "Kent Beck";
        string publisher = "Addison-Wesley";
        int publicationYear = 2002;
        string description = "Unit testing book";

        bookService.AddBook(
            isbn,
            title,
            author,
            publisher,
            publicationYear,
            description);

        Book book = context.Books.Single(b => b.ISBN == isbn);

        Assert.AreEqual(isbn, book.ISBN);
        Assert.AreEqual(title, book.Title);
        Assert.AreEqual(author, book.Author);
        Assert.AreEqual(publisher, book.Publisher);
        Assert.AreEqual(publicationYear, book.PublicationYear);
        Assert.AreEqual(description, book.Description);
    }

    [TestMethod]
    public void EditBook_ShouldUpdateBookInDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var bookService = new BookService(context, dialogService.Object);

        var book = new Book
        {
            ISBN = "978-0000000002",
            Title = "Old title",
            Author = "Old author",
            Publisher = "Old publisher",
            PublicationYear = 2000,
            Description = "Old description"
        };

        context.Books.Add(book);
        context.SaveChanges();

        bookService.EditBook(
            book,
            "978-0000000003",
            "New title",
            "New author",
            "New publisher",
            2024,
            "New description");

        Book updatedBook = context.Books.Single(b => b.BookId == book.BookId);

        Assert.AreEqual("978-0000000003", updatedBook.ISBN);
        Assert.AreEqual("New title", updatedBook.Title);
        Assert.AreEqual("New author", updatedBook.Author);
        Assert.AreEqual("New publisher", updatedBook.Publisher);
        Assert.AreEqual(2024, updatedBook.PublicationYear);
        Assert.AreEqual("New description", updatedBook.Description);
    }

    [TestMethod]
    public void DeleteBook_ShouldRemoveBookFromDatabase()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        dialogService.Setup(ds => ds.Show(It.IsAny<string>())).Returns(true);

        var bookService = new BookService(context, dialogService.Object);

        var book = new Book
        {
            ISBN = "978-0000000004",
            Title = "Book to delete",
            Author = "Author",
            Publisher = "Publisher",
            PublicationYear = 2020,
            Description = "Description"
        };

        context.Books.Add(book);
        context.SaveChanges();

        bookService.DeleteBook(book.BookId);

        bool exists = context.Books.Any(b => b.BookId == book.BookId);

        Assert.IsFalse(exists);
    }

    [TestMethod]
    public void DeleteBook_ShouldNotRemoveBookIfDialogCancelled()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        dialogService.Setup(ds => ds.Show(It.IsAny<string>())).Returns(false);

        var bookService = new BookService(context, dialogService.Object);

        var book = new Book
        {
            ISBN = "978-0000000005",
            Title = "Book not deleted",
            Author = "Author",
            Publisher = "Publisher",
            PublicationYear = 2021,
            Description = "Description"
        };

        context.Books.Add(book);
        context.SaveChanges();

        bookService.DeleteBook(book.BookId);

        bool exists = context.Books.Any(b => b.BookId == book.BookId);

        Assert.IsTrue(exists);
    }

    [TestMethod]
    public void AssignBookToSubject_ShouldCreateManyToManyRelation()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var bookService = new BookService(context, dialogService.Object);

        var book = new Book
        {
            ISBN = "978-0000000006",
            Title = "Course book",
            Author = "Author",
            Publisher = "Publisher",
            PublicationYear = 2022,
            Description = "Description"
        };

        var subject = new Subject
        {
            Name = "Programming",
            Semester = "1",
            Lecturer = "Lecturer",
            CourseCode = "CS-101",
            Title = "Programming",
            Instructor = "Lecturer",
            Schedule = "Monday",
            Description = "Programming course",
            Credits = 5,
            Department = "Computer Science",
            Prerequisites = "None"
        };

        context.Books.Add(book);
        context.Subjects.Add(subject);
        context.SaveChanges();

        bookService.AssignBookToSubject(book.BookId, subject.SubjectId);

        Book updatedBook = context.Books
            .Include(b => b.Subjects)
            .Single(b => b.BookId == book.BookId);

        Assert.IsNotNull(updatedBook.Subjects);
        Assert.IsTrue(updatedBook.Subjects!.Any(s => s.SubjectId == subject.SubjectId));
    }

    [TestMethod]
    public void RemoveBookFromSubject_ShouldRemoveManyToManyRelation()
    {
        using UniversityContext context = CreateContext();

        var dialogService = new Mock<IDialogService>();
        var bookService = new BookService(context, dialogService.Object);

        var book = new Book
        {
            ISBN = "978-0000000007",
            Title = "Course book",
            Author = "Author",
            Publisher = "Publisher",
            PublicationYear = 2022,
            Description = "Description"
        };

        var subject = new Subject
        {
            Name = "Databases",
            Semester = "2",
            Lecturer = "Lecturer",
            CourseCode = "DB-201",
            Title = "Databases",
            Instructor = "Lecturer",
            Schedule = "Tuesday",
            Description = "Databases course",
            Credits = 4,
            Department = "Computer Science",
            Prerequisites = "Programming"
        };

        context.Books.Add(book);
        context.Subjects.Add(subject);
        context.SaveChanges();

        bookService.AssignBookToSubject(book.BookId, subject.SubjectId);
        bookService.RemoveBookFromSubject(book.BookId, subject.SubjectId);

        Book updatedBook = context.Books
            .Include(b => b.Subjects)
            .Single(b => b.BookId == book.BookId);

        Assert.IsNotNull(updatedBook.Subjects);
        Assert.IsFalse(updatedBook.Subjects!.Any(s => s.SubjectId == subject.SubjectId));
    }
}
