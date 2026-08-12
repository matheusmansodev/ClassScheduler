using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Institutions.Errors;

namespace ClassScheduler.Domain.Schedules.Entities
{
    public class Lesson
    {
        public int Id { get; private set; }
        public SchedulingInstructor SchedulingInstructor { get; private set; }
        public Subject Subject { get; private set; }
        public int LessonsPerWeek { get; private set; }
        public int? LessonsPerDay { get; private set; }
        public bool RequiresConsecutiveLessons { get; private set; }
        public int Priority { get; private set; }

        public Lesson(SchedulingInstructor schedulingInstructor, Subject subject, int lessonsPerWeek, bool requiresConsecutiveLessons = false)
        {
            ArgumentNullException.ThrowIfNull(schedulingInstructor);
            ArgumentNullException.ThrowIfNull(subject);

            SchedulingInstructor = schedulingInstructor;
            Subject = subject;
            LessonsPerWeek = lessonsPerWeek;
            RequiresConsecutiveLessons = requiresConsecutiveLessons;
            Priority = 0;
        }

        public void SetInstructor(SchedulingInstructor schedulingInstructor)
        {
            ArgumentNullException.ThrowIfNull(schedulingInstructor);

            SchedulingInstructor = schedulingInstructor;
        }

        public void SetSubject(Subject subject)
        {
            ArgumentNullException.ThrowIfNull(subject);

            Subject = subject;
        }

        public void SetLessonsPerDay(int? lessonsPerDay, int? maxDaily = null)
        {
            if (lessonsPerDay.HasValue && maxDaily.HasValue && lessonsPerDay.Value > maxDaily.Value)
                throw new DomainException(SubjectErrors.DailyQuantityOverMax);

            LessonsPerDay = lessonsPerDay;
        }

        public void SetLessonsPerWeek(int lessonsPerWeek, int? maxWeekly = null)
        {
            if (maxWeekly.HasValue && lessonsPerWeek > maxWeekly.Value)
                throw new DomainException(SubjectErrors.WeeklyQuantityOverMax);

            LessonsPerWeek = lessonsPerWeek;
        }

        public void SetRequiresConsecutiveLessons(bool requiresConsecutiveLessons)
        {
            RequiresConsecutiveLessons = requiresConsecutiveLessons;
        }

        public void IncreasePriority(int amount)
        {
            Priority += amount;
        }

        public void DecreasePriority(int amount)
        {
            Priority -= amount;
        }
    }
}
