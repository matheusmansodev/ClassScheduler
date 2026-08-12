namespace ClassScheduler.Domain.Common.Exceptions
{
    public sealed class DomainException : Exception
    {
        public string ErrorCode { get; }

        public DomainException(string errorCode)
            : base(errorCode)
        {
            ErrorCode = errorCode;
        }
    }
}
