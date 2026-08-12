using System.Text.RegularExpressions;
using ClassScheduler.Domain.Common.Errors;
using ClassScheduler.Domain.Common.Exceptions;

namespace ClassScheduler.Domain.Common.ValueObjects
{
    public sealed record Name
    {
        public const int MinLength = 2;
        public const int DefaultMaxLength = 100;
        public string Value { get; }

        public Name(string value, int maxLength = DefaultMaxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException(NameErrors.Required);

            value = value.Trim();

            if (value.Length < MinLength)
                throw new DomainException(NameErrors.TooShort);

            if (value.Length > maxLength)
                throw new DomainException(NameErrors.TooLong);

            if (Regex.IsMatch(value, @"^[^\p{C}]+$"))
                throw new DomainException(NameErrors.InvalidCharacters);

            Value = value;
        }

        public override string ToString() => Value;
    }
}
