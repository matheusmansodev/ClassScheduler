using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.SchedulingInstructors.Abstractions
{
    public interface ISchedulingInstructorRepository
    {
        Task AddAsync(SchedulingInstructor instructor, CancellationToken cancellationToken);
        Task<SchedulingInstructor?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
    }
}
