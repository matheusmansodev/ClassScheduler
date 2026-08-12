using ClassScheduler.Domain.Common.Exceptions;
using ClassScheduler.Domain.Common.ValueObjects;
using ClassScheduler.Domain.Institutions.Errors;

namespace ClassScheduler.Domain.Institutions.Entities
{
    public class StudentGroup
    {
        public int Id { get; private set; }
        public Name Name { get; private set; }
        public int? AcademicYear { get; private set; }
        public int? AcademicMonth { get; private set; }
        public Institution Institution { get; private set; }

        public StudentGroup(Name name, Institution institution)
        {
            ArgumentNullException.ThrowIfNull(institution);

            Name = name;
            Institution = institution;
        }

        public void SetName(Name name)
        {
            Name = name;
        }

        public void SetAcademicYear(int? academicYear)
        {
            if (academicYear.HasValue && academicYear < 1)
                throw new DomainException(StudentGroupErrors.YearLessThanOne);

            AcademicYear = academicYear;
        }

        public void SetAcademicMonth(int? academicMonth)
        {
            if (academicMonth.HasValue && (academicMonth < 1 || academicMonth > 12))
                throw new DomainException(StudentGroupErrors.MonthOutOfRange);

            AcademicMonth = academicMonth;
        }
    }
}
