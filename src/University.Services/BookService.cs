using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using University.Data;
using University.Interfaces;
using University.Models;

namespace University.Services;

public class BookService : IBookService
{
    private readonly UniversityContext _context;
    private readonly IDialogService _dialogService;

    public BookService(
        UniversityContext context,
        IDialogService dialogService)
    {
        _context = context;
        _dialogService = dialogService;
    }

    public void AddBook(
        string isbn,
        string title,
        string author,
        string publisher,
        int publicationYear,
        string description)
    {
        Book book = new Book
        {
            ISBN = isbn,
            Title = title,
            Author = author,
            Publisher = publisher,
            PublicationYear = publicationYear,
            Description = description
        };

        _context.Books.Add(book);

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to add book to the database");
        }
    }

    public void EditBook(
        Book book,
        string isbn,
        string title,
        string author,
        string publisher,
        int publicationYear,
        string description)
    {
        if (book is null)
        {
            return;
        }

        book.ISBN = isbn;
        book.Title = title;
        book.Author = author;
        book.Publisher = publisher;
        book.PublicationYear = publicationYear;
        book.Description = description;

        _context.Entry(book).State = EntityState.Modified;

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to edit book in the database");
        }
    }

    public void DeleteBook(long bookId)
    {
        Book book = _context.Books.Find(bookId);

        if (book is null)
        {
            return;
        }

        bool? dialogResult = _dialogService.Show(book.Title + " " + book.Author);

        if (dialogResult == false)
        {
            return;
        }

        _context.Books.Remove(book);

        var result = _context.SaveChanges();

        if (result != 1)
        {
            throw new Exception("Failed to remove book from the database");
        }
    }

    public void AssignBookToCourse(long bookId, long courseId)
    {
        Book book = _context.Books
            .Include(b => b.Courses)
            .First(b => b.BookId == bookId);

        Course course = _context.Courses
            .Include(s => s.Books)
            .First(s => s.CourseId == courseId);

        if (book.Courses == null)
        {
            book.Courses = new List<Course>();
        }

        if (!book.Courses.Any(s => s.CourseId == courseId))
        {
            book.Courses.Add(course);
            _context.SaveChanges();
        }
    }

    public void RemoveBookFromCourse(long bookId, long courseId)
    {
        Book book = _context.Books
            .Include(b => b.Courses)
            .First(b => b.BookId == bookId);

        if (book.Courses == null)
        {
            return;
        }

        Course course = book.Courses.FirstOrDefault(s => s.CourseId == courseId);

        if (course is null)
        {
            return;
        }

        book.Courses.Remove(course);
        _context.SaveChanges();
    }
}

