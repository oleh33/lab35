namespace Library.Domain.Entities;

public class Loan
{
    public Guid Id { get; private set; }
    public Guid BookId { get; private set; }
    public Guid MemberId { get; private set; }
    public DateTime BorrowDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public decimal FineAmount { get; private set; }

    public bool IsActive => !ReturnDate.HasValue;
    public bool IsOverdue => IsActive && DateTime.UtcNow > BorrowDate.AddDays(14);

    public Loan(Guid bookId, Guid memberId)
    {
        Id = Guid.NewGuid();
        BookId = bookId;
        MemberId = memberId;
        BorrowDate = DateTime.UtcNow;
    }

    public void Return(DateTime returnDate)
    {
        if (ReturnDate.HasValue)
            throw new InvalidOperationException("Loan already returned");

        ReturnDate = returnDate;
    }

    public void SetFine(decimal amount)
    {
        if (amount < 0) throw new ArgumentException("Fine cannot be negative");
        FineAmount = amount;
    }
}
