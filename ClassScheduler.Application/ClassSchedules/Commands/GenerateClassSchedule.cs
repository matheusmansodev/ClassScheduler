using ClassScheduler.Application.ClassSchedules.Abstractions;
using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.ScheduleTemplates.Abstractions;
using ClassScheduler.Application.ScheduleTemplates.Errors;
using ClassScheduler.Application.StudentGroupLessons.Abstractions;
using ClassScheduler.Application.StudentGroupLessons.Errors;
using ClassScheduler.Application.StudentGroups.Abstractions;
using ClassScheduler.Application.StudentGroups.Errors;
using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Schedules.Entities;
using ClassScheduler.Domain.Schedules.Services;

namespace ClassScheduler.Application.ClassSchedules.Commands
{
    public sealed record GenerateClassScheduleCommand(string Name, string Description, int StudentGroupId, int ScheduleTemplateId);

    public sealed class GenerateClassScheduleCommandHandler
    {
        private readonly IClassScheduleRepository _classScheduleRepository;
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly IScheduleTemplateRepository _scheduleTemplateRepository;
        private readonly IStudentGroupLessonRepository _studentGroupLessonRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        private readonly ScheduleService _scheduleService;

        public GenerateClassScheduleCommandHandler(IClassScheduleRepository classScheduleRepository,
            IStudentGroupRepository studentGroupRepository,
            IScheduleTemplateRepository scheduleTemplateRepository,
            IStudentGroupLessonRepository studentGroupLessonRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext,
            ScheduleService scheduleService)
        {
            _classScheduleRepository = classScheduleRepository;
            _studentGroupRepository = studentGroupRepository;
            _scheduleTemplateRepository = scheduleTemplateRepository;
            _studentGroupLessonRepository = studentGroupLessonRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
            _scheduleService = scheduleService;
        }

        public async Task<int> HandleAsync(GenerateClassScheduleCommand command, CancellationToken cancellationToken)
        {
            StudentGroup? studentGroup = await _studentGroupRepository.GetByIdAsync(command.StudentGroupId, _currentUserContext.InstitutionId, cancellationToken);

            if (studentGroup == null)
                throw new NotFoundException(StudentGroupErrors.NotFound);

            ScheduleTemplate? scheduleTemplate = await _scheduleTemplateRepository.GetByIdAsync(command.ScheduleTemplateId, _currentUserContext.InstitutionId, cancellationToken);

            if (scheduleTemplate == null)
                throw new NotFoundException(ScheduleTemplateErrors.NotFound);

            List<StudentGroupLesson> studentGroupLessons = await _studentGroupLessonRepository.GetByStudentGroupIdAsync(studentGroup.Id, cancellationToken);

            if (studentGroupLessons.Count == 0)
                throw new DomainException(StudentGroupLessonErrors.NoLessonsConfigured);

            ClassSchedule? currentActiveSchedule = await _classScheduleRepository.GetActiveByStudentGroupIdAsync(studentGroup.Id, cancellationToken);
            currentActiveSchedule?.SetIsActive(false);

            var classSchedule = new ClassSchedule(new Name(command.Name), command.Description, studentGroup.Id);
            List<Lesson> lessons = studentGroupLessons.Select(sgl => sgl.Lesson).ToList();

            classSchedule = _scheduleService.GenerateClassSchedule(scheduleTemplate, classSchedule, lessons);

            await _classScheduleRepository.AddAsync(classSchedule, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return classSchedule.Id;
        }
    }
}
