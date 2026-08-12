using System.Text.RegularExpressions;
using ClassScheduler.Domain.Common.Errors;
using ClassScheduler.Domain.Common.Exceptions;

namespace ClassScheduler.Domain.Common.ValueObjects
{
    public sealed record Email
    {
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public string Value { get; }

        public Email(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException(EmailErrors.Empty);

            if (!IsValidFormat(value))
                throw new DomainException(EmailErrors.InvalidFormat);

            Value = value.Trim().ToLowerInvariant();
        }

        private static bool IsValidFormat(string value)
        {
            return EmailRegex.IsMatch(value);
        }
    }
}
