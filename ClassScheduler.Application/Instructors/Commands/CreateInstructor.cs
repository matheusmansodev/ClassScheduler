using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Application.Instructors.Abstractions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;

namespace ClassScheduler.Application.Instructors.Commands
{
    public sealed record CreateInstructorCommand(string Name, string LastName);

    public sealed class CreateInstructorCommandHandler
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateInstructorCommandHandler(IInstructorRepository instructorRepository,
            IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _instructorRepository = instructorRepository;
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateInstructorCommand command, CancellationToken cancellationToken)
        {
            Institution? institution = await _institutionRepository.GetByIdAsync(_currentUserContext.InstitutionId, cancellationToken);

            if (institution is null)
                throw new NotFoundException(InstitutionErrors.NotFound);

            var instructor = new Instructor(new Name(command.Name), new Name(command.LastName), institution);

            await _instructorRepository.AddAsync(instructor, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return instructor.Id;
        }
    }
}
