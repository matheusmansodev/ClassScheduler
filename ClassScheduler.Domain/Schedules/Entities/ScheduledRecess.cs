namespace ClassScheduler.Domain.Schedules.Entities
{
    public class ScheduledRecess : ClassScheduleItem
    {
        public ScheduledRecess(int classScheduleId,
                               DayOfWeek dayOfWeek,
                               int periodOrder)
            : base(classScheduleId, dayOfWeek, periodOrder)
        {
        }
    }
}