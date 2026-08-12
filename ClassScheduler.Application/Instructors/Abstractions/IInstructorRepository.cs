using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Instructors.Abstractions
{
    public interface IInstructorRepository
    {
        Task AddAsync(Instructor instructor, CancellationToken cancellationToken);
        Task<Instructor?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
    }
}
