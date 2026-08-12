using System.Collections.Immutable;
using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Schedules.Errors;

namespace ClassScheduler.Domain.Schedules.ValueObjects
{
    public sealed record ScheduleTemplateDay
    {
        public DayOfWeek DayOfWeek { get; }
        public ImmutableArray<Period> Periods { get; }

        public ScheduleTemplateDay(DayOfWeek dayOfWeek, IEnumerable<Period> periods)
        {
            DayOfWeek = dayOfWeek;

            ArgumentNullException.ThrowIfNull(periods);
            var sortedPeriods = periods.OrderBy(p => p.Order).ToList();

            if (!sortedPeriods.Any(p => !p.Recess))
                throw new DomainException(ScheduleTemplateDayErrors.EmptyPeriods);

            if (sortedPeriods.Select(p => p.Order).Distinct().Count() != sortedPeriods.Count)
                throw new DomainException(ScheduleTemplateDayErrors.DuplicatedOrder);

            if (!IsOrderConsistentWithTime(sortedPeriods))
                throw new DomainException(ScheduleTemplateDayErrors.InvalidOrderTime);

            if (!IsValidTimeRange(sortedPeriods))
                throw new DomainException(ScheduleTemplateDayErrors.InvalidTimeRange);

            Periods = sortedPeriods.ToImmutableArray();
        }

        private static bool IsOrderConsistentWithTime(List<Period> sortedPeriods)
        {
            for (int i = 0; i < sortedPeriods.Count - 1; i++)
            {
                if (sortedPeriods[i].StartsAt > sortedPeriods[i + 1].StartsAt)
                    return false;
            }

            return true;
        }

        private static bool IsValidTimeRange(List<Period> sortedPeriods)
        {
            for (int i = 0; i < sortedPeriods.Count - 1; i++)
            {
                if (sortedPeriods[i].EndsAt > sortedPeriods[i + 1].StartsAt)
                    return false;
            }

            return true;
        }

        public IEnumerable<int> GetAdjacentPeriods(int periodOrder)
        {
            var previousPeriod = Periods.FirstOrDefault(p => p.Order == periodOrder - 1);
            var nextPeriod = Periods.FirstOrDefault(p => p.Order == periodOrder + 1);

            return new[] { previousPeriod?.Order ?? -1, nextPeriod?.Order ?? -1 }.Where(o => o != -1);
        }

        public bool Equals(ScheduleTemplateDay? other)
        {
            if (other is null)
                return false;

            return ReferenceEquals(this, other) ||
                   (DayOfWeek == other.DayOfWeek &&
                   Periods.SequenceEqual(other.Periods));
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(DayOfWeek);

            foreach (var period in Periods)
                hash.Add(period);

            return hash.ToHashCode();
        }
    }
}
