using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Institutions.Commands
{
    public sealed record UpdateInstitutionCommand(int Id, string Name);

    public sealed class UpdateInstitutionCommandHandler
    {
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateInstitutionCommandHandler(IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork)
        {
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(UpdateInstitutionCommand command, CancellationToken cancellationToken)
        {
            Institution? institution = await _institutionRepository.GetByIdAsync(command.Id, cancellationToken);

            if (institution is null)
                throw new NotFoundException(InstitutionErrors.NotFound);

            institution.SetName(new Name(command.Name));

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
