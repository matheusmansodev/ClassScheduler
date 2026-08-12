using ClassScheduler.Domain.Common.ValueObjects;

namespace ClassScheduler.Domain.Schedules.Entities
{
    public class ClassSchedule
    {
        public int Id { get; private set; }
        public Name Name { get; private set; }
        public string Description { get; private set; }
        public int StudentGroupId { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public List<ClassScheduleItem> ScheduledItems { get; private set; } = [];

        public ClassSchedule(Name name, string description, int studentGroupId)
        {
            Name = name;
            Description = description;
            StudentGroupId = studentGroupId;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        public void SetName(Name name)
        {
            Name = name;
        }

        public void SetDescription(string description)
        {
            Description = description;
        }

        public void SetScheduledItems(List<ClassScheduleItem> scheduledItems)
        {
            ScheduledItems = scheduledItems;
        }

        public bool HasLessons()
        {
            return ScheduledItems.Count > 0;
        }

        public void SetIsActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
