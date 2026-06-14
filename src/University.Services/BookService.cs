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

    public void AssignBookToSubject(long bookId, long subjectId)
    {
        Book book = _context.Books
            .Include(b => b.Subjects)
            .First(b => b.BookId == bookId);

        Subject subject = _context.Subjects
            .Include(s => s.Books)
            .First(s => s.SubjectId == subjectId);

        if (book.Subjects == null)
        {
            book.Subjects = new List<Subject>();
        }

        if (!book.Subjects.Any(s => s.SubjectId == subjectId))
        {
            book.Subjects.Add(subject);
            _context.SaveChanges();
        }
    }

    public void RemoveBookFromSubject(long bookId, long subjectId)
    {
        Book book = _context.Books
            .Include(b => b.Subjects)
            .First(b => b.BookId == bookId);

        if (book.Subjects == null)
        {
            return;
        }

        Subject subject = book.Subjects.FirstOrDefault(s => s.SubjectId == subjectId);

        if (subject is null)
        {
            return;
        }

        book.Subjects.Remove(subject);
        _context.SaveChanges();
    }
}
