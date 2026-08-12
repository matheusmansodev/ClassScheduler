namespace ClassScheduler.Application.Common.Exceptions
{
    public sealed class NotFoundException : UseCaseException
    {
        public NotFoundException(string errorCode) : base(errorCode) { }
    }
}
