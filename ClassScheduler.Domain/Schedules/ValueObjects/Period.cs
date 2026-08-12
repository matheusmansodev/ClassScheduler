using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Schedules.Errors;

namespace ClassScheduler.Domain.Schedules.ValueObjects
{
    public sealed record Period
    {
        public int Order { get; }
        public TimeOnly StartsAt { get; }
        public TimeOnly EndsAt { get; }
        public bool Recess { get; }

        public Period(int order, TimeOnly startsAt, TimeOnly endsAt, bool recess)
        {
            if (order < 0)
                throw new DomainException(PeriodErrors.InvalidOrder);

            if (startsAt >= endsAt)
                throw new DomainException(PeriodErrors.InvalidTimeRange);

            Order = order;
            StartsAt = startsAt;
            EndsAt = endsAt;
            Recess = recess;
        }
    }
}
