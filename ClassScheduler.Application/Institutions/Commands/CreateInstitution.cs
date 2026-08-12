using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Institutions.Commands
{
    public sealed record CreateInstitutionCommand(string Name);

    public sealed class CreateInstitutionCommandHandler
    {
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateInstitutionCommandHandler(IInstitutionRepository institutionRepository, 
            IUnitOfWork unitOfWork)
        {
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> HandleAsync(CreateInstitutionCommand command, CancellationToken cancellationToken)
        {
            var institution = new Institution(new Name(command.Name));

            await _institutionRepository.AddAsync(institution, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return institution.Id;
        }
    }
}
