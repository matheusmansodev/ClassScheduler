using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.ScheduleTemplates.Abstractions
{
    public interface IScheduleTemplateRepository
    {
        Task AddAsync(ScheduleTemplate schedule, CancellationToken cancellationToken);
        Task<ScheduleTemplate?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
    }
}
