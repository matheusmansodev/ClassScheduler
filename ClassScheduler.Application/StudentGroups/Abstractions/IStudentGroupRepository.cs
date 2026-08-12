using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.StudentGroups.Abstractions
{
    public interface IStudentGroupRepository
    {
        Task AddAsync(StudentGroup studentGroup, CancellationToken cancellationToken);
        Task<StudentGroup?> GetByIdAsync(int id, int institutionId, CancellationToken cancellationToken);
    }
}
