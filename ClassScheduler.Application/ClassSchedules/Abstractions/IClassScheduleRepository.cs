using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.ClassSchedules.Abstractions
{
    public interface IClassScheduleRepository
    {
        Task AddAsync(ClassSchedule classSchedule, CancellationToken cancellationToken);
        Task<ClassSchedule?> GetActiveByStudentGroupIdAsync(int studentGroupId, CancellationToken cancellationToken);
    }
}
