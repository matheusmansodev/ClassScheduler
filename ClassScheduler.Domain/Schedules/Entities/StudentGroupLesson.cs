namespace ClassScheduler.Domain.Schedules.Entities
{
    public class StudentGroupLesson
    {
        public int StudentGroupId { get; private set; }
        public Lesson Lesson { get; private set; }

        public StudentGroupLesson(int studentGroupId, Lesson lesson)
        {
            ArgumentNullException.ThrowIfNull(lesson);

            StudentGroupId = studentGroupId;
            Lesson = lesson;
        }

        public void SetLesson(Lesson lesson)
        {
            ArgumentNullException.ThrowIfNull(lesson);

            Lesson = lesson;
        }
    }
}
