namespace Biblioteca.Domain.ValueObjects;

using Biblioteca.Domain.Exceptions;
using System.Text.RegularExpressions;

public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new DomainException("Formato de e-mail inválido.");

        Value = value;
    }

    public static implicit operator string(Email email) => email.Value;
    public static implicit operator Email(string value) => new(email: value);
}
