namespace ClassScheduler.Application.Common.Exceptions
{
    public sealed class UnauthorizedException : Exception
    {
        public string ErrorCode { get; }

        public UnauthorizedException(string errorCode) 
            : base(errorCode)
        {
            ErrorCode = errorCode;
        }
    }
}
