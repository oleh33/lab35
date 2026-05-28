using Library.Application.Interfaces;

namespace Library.Application.Services;

public class StandardFineCalculator : IFineCalculator
{
    private const decimal DailyFine = 5.0m; // 5 грн за день

    public decimal CalculateFine(DateTime borrowDate, DateTime? returnDate)
    {
        DateTime dueDate = borrowDate.AddDays(14);
        DateTime endDate = returnDate ?? DateTime.UtcNow;

        if (endDate <= dueDate)
            return 0;

        int overdueDays = (int)(endDate - dueDate).TotalDays;
        return overdueDays * DailyFine;
    }
}
