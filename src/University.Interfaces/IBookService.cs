using University.Models;

namespace University.Interfaces;

public interface IBookService
{
    void AddBook(
        string isbn,
        string title,
        string author,
        string publisher,
        int publicationYear,
        string description);

    void EditBook(
        Book book,
        string isbn,
        string title,
        string author,
        string publisher,
        int publicationYear,
        string description);

    void DeleteBook(long bookId);

    void AssignBookToSubject(long bookId, long subjectId);

    void RemoveBookFromSubject(long bookId, long subjectId);
}
