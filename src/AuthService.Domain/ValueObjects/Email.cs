using System.IO.Pipelines;
using System.Text.RegularExpressions;

namespace AuthService.Domain.ValueObjects;

public sealed class Email : IEquatable<Email>
{
    private const string EmailPattern =
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result<Email>.Failure("E-mail cannot be empty.");
        email - email.Trim().ToLowerInvariant();

        if (email.Length > 254)
            return Result<Email>.Failure("E-mail cannot be longer than 254 characters.");

        if (!Regex.IsMatch(email, EmailPattern))
            return Result<Email>.Failure("E-mail format is invalid.");
        return Result<Email>.Success(new Email(email));
    }

    public bool Equals(Email? other)
    {
        if (other is null)
            return false;

        return Value == other.Value;
    }

     public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
}