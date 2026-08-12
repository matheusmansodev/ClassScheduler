namespace ClassScheduler.Application.Common.Exceptions
{
    public abstract class UseCaseException : Exception
    {
        public string ErrorCode { get; }

        protected UseCaseException(string errorCode) 
            : base(errorCode)
        {
            ErrorCode = errorCode;
        }
    }
}
