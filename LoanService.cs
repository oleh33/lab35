using Library.Domain.Entities;
using Library.Application.Interfaces;

namespace Library.Application.Services;

public class LoanService
{
    private readonly IRepository<Loan, Guid> _loanRepo;
    private readonly IRepository<Book, Guid> _bookRepo;
    private readonly IFineCalculator _fineCalculator;

    public LoanService(IRepository<Loan, Guid> loanRepo, IRepository<Book, Guid> bookRepo, IFineCalculator fineCalculator)
    {
        _loanRepo = loanRepo;
        _bookRepo = bookRepo;
        _fineCalculator = fineCalculator;
    }

    public async Task<Result<Loan>> BorrowBookAsync(Guid bookId, Guid memberId)
    {
        var book = _bookRepo.GetById(bookId);
        if (book == null || !book.IsAvailable)
            return Result<Loan>.Failure("Книга недоступна");

        var loan = new Loan(bookId, memberId);
        book.Borrow();

        _loanRepo.Add(loan);
        _bookRepo.Update(book);

        return Result<Loan>.Success(loan);
    }

    public async Task<Result<decimal>> ReturnBookAsync(Guid loanId)
    {
        var loan = _loanRepo.GetById(loanId);
        if (loan == null || !loan.IsActive)
            return Result<decimal>.Failure("Позика не знайдена або вже повернута");

        var returnDate = DateTime.UtcNow;
        loan.Return(returnDate);

        decimal fine = _fineCalculator.CalculateFine(loan.BorrowDate, returnDate);
        loan.SetFine(fine);

        var book = _bookRepo.GetById(loan.BookId);
        if (book != null) book.Return();

        _loanRepo.Update(loan);
        _bookRepo.Update(book!);

        return Result<decimal>.Success(fine);
    }

    public IEnumerable<Loan> GetActiveLoans() => _loanRepo.GetAll().Where(l => l.IsActive);
}
