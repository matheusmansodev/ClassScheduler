namespace ClassScheduler.Domain.Schedules.Entities
{
    public abstract class ClassScheduleItem
    {
        public int Id { get; protected set; }
        public int ClassScheduleId { get; protected set; }
        public DayOfWeek DayOfWeek { get; protected set; }
        public int PeriodOrder { get; protected set; }

        public ClassScheduleItem(int classScheduleId, DayOfWeek dayOfWeek, int periodOrder)
        {
            ClassScheduleId = classScheduleId;
            DayOfWeek = dayOfWeek;
            PeriodOrder = periodOrder;
        }
    }
}
