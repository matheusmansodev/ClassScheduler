using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.Lessons.Abstractions
{
    public interface ILessonRepository
    {
        Task AddAsync(Lesson lesson, CancellationToken cancellationToken);
        Task<Lesson?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
        Task<List<Lesson>> GetByIdsAsync(List<int> ids, int institutionId, CancellationToken cancellationToken);
    }
}
