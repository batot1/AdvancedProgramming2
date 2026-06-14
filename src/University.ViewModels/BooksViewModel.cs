using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Input;
using University.Data;
using University.Interfaces;
using University.Models;

namespace University.ViewModels;

public class BooksViewModel : ViewModelBase
{
    private readonly UniversityContext _context;
    private readonly IBookService _bookService;

    public ObservableCollection<Book> Books { get; set; }

    private Book? _selectedBook;
    public Book? SelectedBook
    {
        get { return _selectedBook; }
        set
        {
            _selectedBook = value;
            OnPropertyChanged(nameof(SelectedBook));
        }
    }

    private string _isbn = string.Empty;
    public string ISBN
    {
        get { return _isbn; }
        set { _isbn = value; OnPropertyChanged(nameof(ISBN)); }
    }

    private string _title = string.Empty;
    public string Title
    {
        get { return _title; }
        set { _title = value; OnPropertyChanged(nameof(Title)); }
    }

    private string _author = string.Empty;
    public string Author
    {
        get { return _author; }
        set { _author = value; OnPropertyChanged(nameof(Author)); }
    }

    private string _publisher = string.Empty;
    public string Publisher
    {
        get { return _publisher; }
        set { _publisher = value; OnPropertyChanged(nameof(Publisher)); }
    }

    private int _publicationYear;
    public int PublicationYear
    {
        get { return _publicationYear; }
        set { _publicationYear = value; OnPropertyChanged(nameof(PublicationYear)); }
    }

    private string _description = string.Empty;
    public string Description
    {
        get { return _description; }
        set { _description = value; OnPropertyChanged(nameof(Description)); }
    }

    private string _response = string.Empty;
    public string Response
    {
        get { return _response; }
        set { _response = value; OnPropertyChanged(nameof(Response)); }
    }

    public ICommand Add { get; }
    public ICommand LoadSelected { get; }
    public ICommand SaveSelected { get; }
    public ICommand DeleteSelected { get; }
    public ICommand Clear { get; }

    public BooksViewModel(UniversityContext context, IBookService bookService)
    {
        _context = context;
        _bookService = bookService;

        _context.Database.EnsureCreated();
        _context.Books.Load();
        Books = _context.Books.Local.ToObservableCollection();

        Add = new RelayCommand(AddBook);
        LoadSelected = new RelayCommand(LoadSelectedBook);
        SaveSelected = new RelayCommand(SaveSelectedBook);
        DeleteSelected = new RelayCommand(DeleteSelectedBook);
        Clear = new RelayCommand(ClearForm);
    }

    private void AddBook()
    {
        _bookService.AddBook(ISBN, Title, Author, Publisher, PublicationYear, Description);
        ClearForm();
        Response = "Book added";
    }

    private void LoadSelectedBook()
    {
        if (SelectedBook is null)
        {
            Response = "Select book first";
            return;
        }

        ISBN = SelectedBook.ISBN;
        Title = SelectedBook.Title;
        Author = SelectedBook.Author;
        Publisher = SelectedBook.Publisher;
        PublicationYear = SelectedBook.PublicationYear;
        Description = SelectedBook.Description;
        Response = "Book loaded";
    }

    private void SaveSelectedBook()
    {
        if (SelectedBook is null)
        {
            Response = "Select book first";
            return;
        }

        _bookService.EditBook(SelectedBook, ISBN, Title, Author, Publisher, PublicationYear, Description);
        Response = "Book updated";
    }

    private void DeleteSelectedBook()
    {
        if (SelectedBook is null)
        {
            Response = "Select book first";
            return;
        }

        _bookService.DeleteBook(SelectedBook.BookId);
        ClearForm();
        Response = "Book deleted";
    }

    private void ClearForm()
    {
        ISBN = string.Empty;
        Title = string.Empty;
        Author = string.Empty;
        Publisher = string.Empty;
        PublicationYear = 0;
        Description = string.Empty;
        SelectedBook = null;
    }
}

