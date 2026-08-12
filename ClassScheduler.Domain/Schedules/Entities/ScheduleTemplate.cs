using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Schedules.ValueObjects;

namespace ClassScheduler.Domain.Schedules.Entities
{
    public class ScheduleTemplate
    {
        public int Id { get; private set; }
        public int InstitutionId { get; private set; }
        public Name Name { get; private set; }
        public List<ScheduleTemplateDay> ScheduleTemplateDays { get; private set; } = [];

        public ScheduleTemplate(int institutionId, Name name)
        {
            InstitutionId = institutionId;
            Name = name;
        }

        public void SetName(Name name)
        {
            Name = name;
        }

        public void SetScheduleDays(List<ScheduleTemplateDay> scheduleTemplateDays)
        {
            ScheduleTemplateDays = scheduleTemplateDays;
        }

        public int GetAvailablePeriodsCount()
        {
            return ScheduleTemplateDays.Sum(sd => sd.Periods.Count(p => !p.Recess));
        }

        public bool Contains(ScheduleTemplate other)
        {
            ArgumentNullException.ThrowIfNull(other);

            foreach (var otherDay in other.ScheduleTemplateDays)
            {
                var matchingDay = ScheduleTemplateDays.FirstOrDefault(d => d.DayOfWeek == otherDay.DayOfWeek);

                if (matchingDay is null)
                    return false;

                bool allPeriodsCovered = otherDay.Periods.All(op => matchingDay.Periods.Contains(op));

                if (!allPeriodsCovered)
                    return false;
            }

            return true;
        }
    }
}
