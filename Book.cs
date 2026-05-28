namespace Library.Domain.Entities;

public class Book
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string ISBN { get; private set; }
    public bool IsAvailable { get; private set; } = true;

    public Book(string title, string author, string isbn)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required", nameof(title));
        if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author is required", nameof(author));
        if (string.IsNullOrWhiteSpace(isbn)) throw new ArgumentException("ISBN is required", nameof(isbn));

        Id = Guid.NewGuid();
        Title = title;
        Author = author;
        ISBN = isbn;
    }

    public void Borrow() => IsAvailable = false;
    public void Return() => IsAvailable = true;
}
