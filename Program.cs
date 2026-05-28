using Library.Application.Services;
using Library.Infrastructure.Persistence;
using Library.Infrastructure.Repositories;
using Library.Domain.Entities;

class Program
{
    private static readonly string DataPath = "data";

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Library Management System - Lab 35 ===\n");

        var bookStore = new JsonDataStore<Book>(Path.Combine(DataPath, "books.json"));
        var memberStore = new JsonDataStore<Member>(Path.Combine(DataPath, "members.json"));
        var loanStore = new JsonDataStore<Loan>(Path.Combine(DataPath, "loans.json"));

        var bookRepo = new InMemoryRepository<Book, Guid>();
        var memberRepo = new InMemoryRepository<Member, Guid>();
        var loanRepo = new InMemoryRepository<Loan, Guid>();

        // Load data
        var books = await bookStore.LoadAsync();
        var members = await memberStore.LoadAsync();
        var loans = await loanStore.LoadAsync();

        foreach (var b in books) bookRepo.Add(b);
        foreach (var m in members) memberRepo.Add(m);
        foreach (var l in loans) loanRepo.Add(l);

        var fineCalculator = new StandardFineCalculator();
        var loanService = new LoanService(loanRepo, bookRepo, fineCalculator);

        await ShowMainMenu(loanService, bookRepo, memberRepo, loanRepo, bookStore, memberStore, loanStore);
    }

    static async Task ShowMainMenu(LoanService loanService, IRepository<Book, Guid> bookRepo, 
        IRepository<Member, Guid> memberRepo, IRepository<Loan, Guid> loanRepo,
        IDataStore<Book> bookStore, IDataStore<Member> memberStore, IDataStore<Loan> loanStore)
    {
        while (true)
        {
            Console.WriteLine("\n=== Головне меню ===");
            Console.WriteLine("1. Додати книгу");
            Console.WriteLine("2. Видача книги");
            Console.WriteLine("3. Повернення книги");
            Console.WriteLine("4. Активні позики");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("6. Зберегти дані");
            Console.WriteLine("0. Вихід");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddBook(bookRepo, bookStore);
                    break;
                case "2":
                    await BorrowBook(loanService, bookRepo, memberRepo);
                    break;
                case "3":
                    await ReturnBook(loanService, loanRepo);
                    break;
                case "4":
                    ShowActiveLoans(loanRepo);
                    break;
                case "5":
                    ShowStatistics(loanRepo, bookRepo);
                    break;
                case "6":
                    await SaveAllData(bookRepo, memberRepo, loanRepo, bookStore, memberStore, loanStore);
                    break;
                case "0":
                    return;
            }
        }
    }

    // ... (other methods would go here - I can generate them if needed)
    static async Task SaveAllData(...) { /* implementation */ }
}
