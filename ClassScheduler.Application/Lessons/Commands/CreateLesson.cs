using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Lessons.Abstractions;
using ClassScheduler.Application.SchedulingInstructors.Abstractions;
using ClassScheduler.Application.SchedulingInstructors.Errors;
using ClassScheduler.Application.Subjects.Abstractions;
using ClassScheduler.Application.Subjects.Errors;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.Lessons.Commands
{
    public sealed record CreateLessonCommand(int SchedulingInstructorId, int SubjectId, int LessonsPerWeek, bool? RequiresConsecutiveLessons);

    public sealed class CreateLessonCommandHandler
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly ISchedulingInstructorRepository _schedulingInstructorRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public CreateLessonCommandHandler(ILessonRepository lessonRepository,
            ISchedulingInstructorRepository schedulingInstructorRepository,
            ISubjectRepository subjectRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _lessonRepository = lessonRepository;
            _schedulingInstructorRepository = schedulingInstructorRepository;
            _subjectRepository = subjectRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task<int> HandleAsync(CreateLessonCommand command, CancellationToken cancellationToken)
        {
            SchedulingInstructor? schedulingInstructor = await _schedulingInstructorRepository.GetByIdAsync(command.SchedulingInstructorId, _currentUserContext.InstitutionId, cancellationToken);

            if (schedulingInstructor is null)
                throw new NotFoundException(SchedulingInstructorErrors.NotFound);

            Subject? subject = await _subjectRepository.GetByIdAsync(command.SubjectId, _currentUserContext.InstitutionId, cancellationToken);

            if (subject is null)
                throw new NotFoundException(SubjectErrors.NotFound);

            var lesson = command.RequiresConsecutiveLessons.HasValue
                ? new Lesson(schedulingInstructor, subject, command.LessonsPerWeek, command.RequiresConsecutiveLessons.Value)
                : new Lesson(schedulingInstructor, subject, command.LessonsPerWeek);

            await _lessonRepository.AddAsync(lesson, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return lesson.Id;
        }
    }
}
