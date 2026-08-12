using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Application.Subjects.Abstractions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Subjects.Commands
{
    public sealed record CreateSubjectCommand(string Name);

    public sealed class CreateSubjectCommandHandler
    {
        private readonly ISubjectRepository _subjectRepository;
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateSubjectCommandHandler(ISubjectRepository subjectRepository,
            IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _subjectRepository = subjectRepository;
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateSubjectCommand command, CancellationToken cancellationToken)
        {
            Institution? institution = await _institutionRepository.GetByIdAsync(_currentUserContext.InstitutionId, cancellationToken);

            if (institution is null)
                throw new NotFoundException(InstitutionErrors.NotFound);

            var subject = new Subject(new Name(command.Name), institution);

            await _subjectRepository.AddAsync(subject, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return subject.Id;
        }
    }
}
