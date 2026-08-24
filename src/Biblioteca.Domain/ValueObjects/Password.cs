namespace Biblioteca.Domain.ValueObjects;

using Biblioteca.Domain.Exceptions;

public record Password
{
    public string Value { get; }

    public Password(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length < 8)
            throw new DomainException("A senha deve possuir no mínimo 8 caracteres.");

        Value = value;
    }

    public static implicit operator string(Password password) => password.Value;
    public static implicit operator Password(string value) => new(value);
}
