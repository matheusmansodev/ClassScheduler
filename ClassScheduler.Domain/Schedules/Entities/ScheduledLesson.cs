namespace ClassScheduler.Domain.Schedules.Entities
{
    public class ScheduledLesson : ClassScheduleItem
    {
        public Lesson Lesson { get; private set; }

        public ScheduledLesson(int classScheduleId,
                               DayOfWeek dayOfWeek,
                               int periodOrder,
                               Lesson lesson)
            : base(classScheduleId, dayOfWeek, periodOrder)
        {
            ArgumentNullException.ThrowIfNull(lesson);

            Lesson = lesson;
        }

        public void SetPeriodOrder(int periodOrder)
        {
            PeriodOrder = periodOrder;
        }

        public void SetLesson(Lesson lesson)
        {
            ArgumentNullException.ThrowIfNull(lesson);

            Lesson = lesson;
        }
    }
}
