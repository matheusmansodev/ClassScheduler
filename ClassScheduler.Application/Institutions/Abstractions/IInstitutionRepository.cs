using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Institutions.Abstractions
{
    public interface IInstitutionRepository
    {
        Task AddAsync(Institution institution, CancellationToken cancellationToken);
        Task<Institution?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
