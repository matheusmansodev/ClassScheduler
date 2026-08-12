using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Instructors.Abstractions;
using ClassScheduler.Application.Instructors.Errors;
using ClassScheduler.Application.ScheduleTemplates.Abstractions;
using ClassScheduler.Application.ScheduleTemplates.Errors;
using ClassScheduler.Application.SchedulingInstructors.Abstractions;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.SchedulingInstructors.Commands
{
    public sealed record CreateSchedulingInstructorCommand(int InstructorId, int InstitutionScheduleId, int WorkingScheduleId);

    public sealed class CreateSchedulingInstructorCommandHandler
    {
        private readonly ISchedulingInstructorRepository _schedulingInstructorRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IScheduleTemplateRepository _scheduleTemplateRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateSchedulingInstructorCommandHandler(ISchedulingInstructorRepository schedulingInstructorRepository,
            IInstructorRepository instructorRepository,
            IScheduleTemplateRepository scheduleTemplateRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _schedulingInstructorRepository = schedulingInstructorRepository;
            _instructorRepository = instructorRepository;
            _scheduleTemplateRepository = scheduleTemplateRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateSchedulingInstructorCommand command, CancellationToken cancellationToken)
        {
            Instructor? instructor = await _instructorRepository.GetByIdAsync(command.InstructorId, _currentUserContext.InstitutionId, cancellationToken);

            if (instructor is null)
                throw new NotFoundException(InstructorErrors.NotFound);

            ScheduleTemplate? institutionSchedule = await _scheduleTemplateRepository.GetByIdAsync(command.InstitutionScheduleId, _currentUserContext.InstitutionId, cancellationToken);

            if (institutionSchedule is null)
                throw new NotFoundException(ScheduleTemplateErrors.NotFound);

            ScheduleTemplate? workingSchedule = await _scheduleTemplateRepository.GetByIdAsync(command.WorkingScheduleId, _currentUserContext.InstitutionId, cancellationToken);

            if (workingSchedule is null)
                throw new NotFoundException(ScheduleTemplateErrors.NotFound);

            var schedulingInstructor = new SchedulingInstructor(instructor.Id, institutionSchedule, workingSchedule);

            await _schedulingInstructorRepository.AddAsync(schedulingInstructor, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return schedulingInstructor.Id;
        }
    }
}
