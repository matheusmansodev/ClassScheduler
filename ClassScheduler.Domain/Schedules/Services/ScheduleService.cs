using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Schedules.Entities;
using ClassScheduler.Domain.Schedules.Errors;
using ClassScheduler.Domain.Schedules.Utilities;
using ClassScheduler.Domain.Schedules.ValueObjects;

namespace ClassScheduler.Domain.Schedules.Services
{
    public class ScheduleService
    {
        private readonly LessonPriorityService _priorityService;

        public ScheduleService(LessonPriorityService priorityService)
        {
            _priorityService = priorityService;
        }

        public ClassSchedule GenerateClassSchedule(ScheduleTemplate template, ClassSchedule classSchedule, List<Lesson> lessons)
        {
            ValidateSchedulingCapacity(template, lessons);

            int availableSchedulingDays = template.ScheduleTemplateDays.Count(sd => sd.Periods.Any(p => !p.Recess));

            List<Lesson> lessonsOrderedByPriority = _priorityService.DefineLessonPriority(lessons, availableSchedulingDays);

            var shuffledDays = Randomizer.Shuffle(template.ScheduleTemplateDays);

            List<ScheduledLesson> scheduledLessons = new List<ScheduledLesson>();

            foreach (var lesson in lessonsOrderedByPriority)
            {
                for (int i = 0; i < lesson.LessonsPerWeek; i++)
                {
                    foreach (var day in shuffledDays)
                    {
                        ScheduleDay? availablePeriods = lesson.SchedulingInstructor.GetAvailablePeriods(scheduledLessons, day.DayOfWeek).FirstOrDefault();

                        if (availablePeriods == null || !availablePeriods.PeriodOrders.Any())
                            continue;

                        IEnumerable<ScheduledLesson> scheduledLessonsOnDay = scheduledLessons.Where(sl => sl.DayOfWeek == day.DayOfWeek);

                        int periodOrder = FindBestPeriod(day, scheduledLessonsOnDay, availablePeriods, lesson);

                        if (periodOrder != -1)
                        {
                            scheduledLessons.Add(new ScheduledLesson(classSchedule.Id, day.DayOfWeek, periodOrder, lesson));
                            break;
                        }
                    }
                }

                int scheduledSubjectLessonsCount = scheduledLessons.Count(sl => sl.Lesson.Id == lesson.Id);

                if (scheduledSubjectLessonsCount != lesson.LessonsPerWeek)
                    throw new DomainException(ScheduleServiceErrors.NotAllLessonsScheduled);
            }

            var scheduleItems = new List<ClassScheduleItem>(scheduledLessons);
            List<ClassScheduleItem> classScheduleItems = PopulateSchedule(template, classSchedule.Id, scheduleItems);

            classSchedule.SetScheduledItems(classScheduleItems);

            return classSchedule;
        }

        private void ValidateSchedulingCapacity(ScheduleTemplate template, List<Lesson> lessons)
        {
            int totalPeriods = template.GetAvailablePeriodsCount();
            int totalLessonsPerWeek = lessons.Sum(l => l.LessonsPerWeek);

            if (totalLessonsPerWeek != totalPeriods)
                throw new DomainException(ScheduleServiceErrors.SchedulingCapacityMismatch);
        }

        private int FindBestPeriod(ScheduleTemplateDay templateDay, IEnumerable<ScheduledLesson> scheduledLessonsOnDay, ScheduleDay availablePeriods, Lesson lesson)
        {
            IEnumerable<ScheduledLesson> specificLessonsOnDay = scheduledLessonsOnDay.Where(sl => sl.Lesson.Id == lesson.Id);

            if (specificLessonsOnDay.Any() && lesson.RequiresConsecutiveLessons)
            {
                foreach (var specificLessonOnDay in specificLessonsOnDay)
                {
                    IEnumerable<int> adjacentPeriods = templateDay.GetAdjacentPeriods(specificLessonOnDay.PeriodOrder);

                    IEnumerable<int> availableAdjacentPeriods = availablePeriods.PeriodOrders.Intersect(adjacentPeriods);

                    if (availableAdjacentPeriods.Any())
                    {
                        return Randomizer.Shuffle(availableAdjacentPeriods).First();
                    }
                }

                return -1;
            }

            var shuffledAvailablePeriodOrders = Randomizer.Shuffle(availablePeriods.PeriodOrders);

            foreach (var period in shuffledAvailablePeriodOrders)
            {
                if (!scheduledLessonsOnDay.Any(sl => sl.PeriodOrder == period))
                {
                    return period;
                }
            }

            return -1;
        }

        private List<ClassScheduleItem> PopulateSchedule(ScheduleTemplate template, int classScheduleId, IEnumerable<ClassScheduleItem> scheduledLessons)
        {
            IEnumerable<ScheduledRecess> scheduledRecesses = template.ScheduleTemplateDays
                .SelectMany(st => st.Periods
                    .Where(p => p.Recess)
                    .Select(p => new ScheduledRecess(classScheduleId, st.DayOfWeek, p.Order)));

            List<ClassScheduleItem> orderedScheduledItems = scheduledLessons
                 .Concat(scheduledRecesses)
                 .OrderBy(csi => csi.DayOfWeek)
                 .ThenBy(csi => csi.PeriodOrder)
                 .ToList();

            return orderedScheduledItems;
        }
    }
}
