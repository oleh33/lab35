namespace Library.Domain.Entities;

public class Member
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public DateTime JoinDate { get; private set; }

    public Member(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required");
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email is required");

        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        JoinDate = DateTime.UtcNow;
    }
}
