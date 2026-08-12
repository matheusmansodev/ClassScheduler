using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Subjects.Abstractions
{
    public interface ISubjectRepository
    {
        Task AddAsync(Subject subject, CancellationToken cancellationToken);
        Task<Subject?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
    }
}
