using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Application.StudentGroups.Abstractions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.StudentGroups.Commands
{
    public sealed record CreateStudentGroupCommand(string Name);

    public sealed class CreateStudentGroupCommandHandler
    {
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateStudentGroupCommandHandler(IStudentGroupRepository studentGroupRepository,
            IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _studentGroupRepository = studentGroupRepository;
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateStudentGroupCommand command, CancellationToken cancellationToken)
        {
            Institution? institution = await _institutionRepository.GetByIdAsync(_currentUserContext.InstitutionId, cancellationToken);

            if (institution is null)
                throw new NotFoundException(InstitutionErrors.NotFound);

            var studentGroup = new StudentGroup(new Name(command.Name), institution);

            await _studentGroupRepository.AddAsync(studentGroup, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return studentGroup.Id;
        }
    }
}
