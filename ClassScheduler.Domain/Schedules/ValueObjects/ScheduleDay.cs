using System.Collections.Immutable;

namespace ClassScheduler.Domain.Schedules.ValueObjects
{
    public sealed record ScheduleDay
    {
        public DayOfWeek DayOfWeek { get; }
        public ImmutableArray<int> PeriodOrders { get; }

        public ScheduleDay(DayOfWeek dayOfWeek, IEnumerable<int> periodOrders)
        {
            ArgumentNullException.ThrowIfNull(periodOrders);

            DayOfWeek = dayOfWeek;
            PeriodOrders = periodOrders.Distinct().Order().ToImmutableArray();
        }

        public bool Equals(ScheduleDay? other)
        {
            if (other is null)
                return false;

            return ReferenceEquals(this, other) ||
                   (DayOfWeek == other.DayOfWeek &&
                   PeriodOrders.SequenceEqual(other.PeriodOrders));
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(DayOfWeek);

            foreach (var period in PeriodOrders)
                hash.Add(period);

            return hash.ToHashCode();
        }
    }
}
