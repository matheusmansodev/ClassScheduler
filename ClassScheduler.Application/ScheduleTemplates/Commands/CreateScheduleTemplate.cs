using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Institutions.Abstractions;
using ClassScheduler.Application.Institutions.Errors;
using ClassScheduler.Application.ScheduleTemplates.Abstractions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.ScheduleTemplates.Commands
{
    public sealed record CreateScheduleTemplateCommand(string Name);

    public sealed class CreateScheduleTemplateHandler
    {
        private readonly IScheduleTemplateRepository _scheduleTemplateRepository;
        private readonly IInstitutionRepository _institutionRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateScheduleTemplateHandler(IScheduleTemplateRepository scheduleTemplateRepository,
            IInstitutionRepository institutionRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _scheduleTemplateRepository = scheduleTemplateRepository;
            _institutionRepository = institutionRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateScheduleTemplateCommand command, CancellationToken cancellationToken)
        {
            Institution? institution = await _institutionRepository.GetByIdAsync(_currentUserContext.InstitutionId, cancellationToken);

            if (institution == null)
                throw new NotFoundException(InstitutionErrors.NotFound);

            var scheduleTemplate = new ScheduleTemplate(_currentUserContext.InstitutionId, new Name(command.Name));

            await _scheduleTemplateRepository.AddAsync(scheduleTemplate, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return scheduleTemplate.Id;
        }
    }
}
