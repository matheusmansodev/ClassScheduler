using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.StudentGroupLessons.Abstractions
{
    public interface IStudentGroupLessonRepository
    {
        Task AddAsync(StudentGroupLesson studentGroupLesson, CancellationToken cancellationToken);
        Task<List<StudentGroupLesson>> GetByStudentGroupIdAsync(int studentGroupId, CancellationToken cancellationToken);
    }
}
