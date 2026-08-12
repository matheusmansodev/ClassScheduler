using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Schedules.Entities;
using ClassScheduler.Domain.Schedules.Heuristics;
using ClassScheduler.Domain.Schedules.Utilities;

namespace ClassScheduler.Domain.Schedules.Services
{
    public class LessonPriorityService
    {
        public List<Lesson> DefineLessonPriority(List<Lesson> lessons, int daysPerWeek)
        {
            lessons = Randomizer.Shuffle(lessons);

            foreach (var lesson in lessons)
            {
                if (lesson.LessonsPerDay == 1 || lesson.LessonsPerWeek == daysPerWeek)
                    lesson.IncreasePriority(PriorityWeights.DailyLimit);

                float lessonAvailabilityRatio = CalculateLessonAvailabilityRatio(lesson.LessonsPerWeek, lesson.SchedulingInstructor.WorkingSchedule.GetAvailablePeriodsCount());

                if (lessonAvailabilityRatio < 0.4)
                    lesson.IncreasePriority(PriorityWeights.LowAvailability);

                else if (lessonAvailabilityRatio < 0.8)
                    lesson.IncreasePriority(PriorityWeights.MediumAvailability);

                else if (lessonAvailabilityRatio < 1)
                    lesson.IncreasePriority(PriorityWeights.HighAvailability);

                else
                    lesson.IncreasePriority(PriorityWeights.CriticalAvailability);

                if (lesson.LessonsPerWeek > daysPerWeek && lesson.RequiresConsecutiveLessons)
                    lesson.IncreasePriority(PriorityWeights.RequiresConsecutiveLessons);
            }

            return lessons.OrderByDescending(l => l.Priority).ToList();
        }

        private float CalculateLessonAvailabilityRatio(int weeklyPeriods, int availablePeriods)
        {
            if (availablePeriods == 0)
                throw new ArgumentException("Available periods cannot be zero.");

            if (weeklyPeriods >= availablePeriods)
                throw new DomainException("Weekly periods cannot exceed available periods.");

            return (float)weeklyPeriods / availablePeriods;
        }
    }
}
