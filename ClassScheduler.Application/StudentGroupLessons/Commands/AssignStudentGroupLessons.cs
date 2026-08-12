using ClassScheduler.Application.Common.Abstractions;
using ClassScheduler.Application.Common.Exceptions;
using ClassScheduler.Application.Lessons.Abstractions;
using ClassScheduler.Application.Lessons.Errors;
using ClassScheduler.Application.StudentGroupLessons.Abstractions;
using ClassScheduler.Application.StudentGroups.Abstractions;
using ClassScheduler.Application.StudentGroups.Errors;
using ClassScheduler.Domain.Institutions.Entities;
using ClassScheduler.Domain.Schedules.Entities;

namespace ClassScheduler.Application.StudentGroupLessons.Commands
{
    public sealed record AssignStudentGroupLessonsCommand(int StudentGroupId, List<int> LessonIds);

    public sealed class AssignStudentGroupLessonsCommandHandler
    {
        private readonly IStudentGroupLessonRepository _studentGroupLessonRepository;
        private readonly IStudentGroupRepository _studentGroupRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserContext _currentUserContext;

        public AssignStudentGroupLessonsCommandHandler(IStudentGroupLessonRepository studentGroupLessonRepository,
            IStudentGroupRepository studentGroupRepository,
            ILessonRepository lessonRepository,
            IUnitOfWork unitOfWork,
            ICurrentUserContext currentUserContext)
        {
            _studentGroupLessonRepository = studentGroupLessonRepository;
            _studentGroupRepository = studentGroupRepository;
            _lessonRepository = lessonRepository;
            _unitOfWork = unitOfWork;
            _currentUserContext = currentUserContext;
        }

        public async Task HandleAsync(AssignStudentGroupLessonsCommand command, CancellationToken cancellationToken)
        {
            StudentGroup? studentGroup = await _studentGroupRepository.GetByIdAsync(command.StudentGroupId, _currentUserContext.InstitutionId, cancellationToken);

            if (studentGroup == null)
                throw new NotFoundException(StudentGroupErrors.NotFound);

            List<int> distinctLessonIds = command.LessonIds.Distinct().ToList();

            List<Lesson> lessons = await _lessonRepository.GetByIdsAsync(distinctLessonIds, _currentUserContext.InstitutionId, cancellationToken);

            if(distinctLessonIds.Except(lessons.Select(l => l.Id)).Any())
                throw new NotFoundException(LessonErrors.NotFound);

            foreach (var lesson in lessons)
            {
                var studentGroupLesson = new StudentGroupLesson(studentGroup.Id, lesson);

                await _studentGroupLessonRepository.AddAsync(studentGroupLesson, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
