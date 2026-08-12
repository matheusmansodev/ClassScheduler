using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Schedules.Errors;
using ClassScheduler.Domain.Schedules.ValueObjects;

namespace ClassScheduler.Domain.Schedules.Entities
{
    public class SchedulingInstructor
    {
        public int Id { get; private set; }
        public int InstructorId { get; private set; }
        public ScheduleTemplate WorkingSchedule { get; private set; }

        public SchedulingInstructor(int instructorId, ScheduleTemplate institutionSchedule, ScheduleTemplate workingSchedule)
        {
            InstructorId = instructorId;
            WorkingSchedule = ValidateWorkingSchedule(institutionSchedule, workingSchedule);
        }

        public void SetWorkingSchedule(ScheduleTemplate institutionSchedule, ScheduleTemplate workingSchedule)
        {
            WorkingSchedule = ValidateWorkingSchedule(institutionSchedule, workingSchedule);
        }

        public ScheduleTemplate ValidateWorkingSchedule(ScheduleTemplate institutionSchedule, ScheduleTemplate workingSchedule)
        {
            ArgumentNullException.ThrowIfNull(institutionSchedule);
            ArgumentNullException.ThrowIfNull(workingSchedule);

            if (workingSchedule.GetAvailablePeriodsCount() == 0)
                throw new DomainException(SchedulingInstructorErrors.NoAvailablePeriods);

            if (!institutionSchedule.Contains(workingSchedule))
                throw new DomainException(SchedulingInstructorErrors.WorkingScheduleMismatch);

            return workingSchedule;
        }

        public IEnumerable<ScheduleDay> GetAvailablePeriods(IEnumerable<ScheduledLesson> scheduledLessons, DayOfWeek? dayOfWeek = null)
        {
            ArgumentNullException.ThrowIfNull(scheduledLessons);

            var allAvailablePeriods = new List<ScheduleDay>();

            foreach (var day in WorkingSchedule.ScheduleTemplateDays)
            {
                if (dayOfWeek != null && day.DayOfWeek != dayOfWeek)
                    continue;

                IEnumerable<int> dailyPeriodsOrders = day.Periods
                    .Where(p => !p.Recess)
                    .Select(p => p.Order);

                IEnumerable<int> scheduledPeriodsOrders = scheduledLessons
                    .Where(sl => sl.DayOfWeek == day.DayOfWeek)
                    .Select(sl => sl.PeriodOrder);

                IEnumerable<int> availablePeriodsOrders = dailyPeriodsOrders
                    .Except(scheduledPeriodsOrders);

                allAvailablePeriods.Add(new ScheduleDay(day.DayOfWeek, availablePeriodsOrders));
            }

            return allAvailablePeriods;
        }
    }
}
