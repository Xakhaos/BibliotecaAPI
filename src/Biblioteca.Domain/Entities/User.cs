namespace Biblioteca.Domain.Entities;

using Biblioteca.Domain.ValueObjects;

public class User
{
    public Guid Id { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }

    public User(Guid id, Email email, string passwordHash, string role)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }
}
