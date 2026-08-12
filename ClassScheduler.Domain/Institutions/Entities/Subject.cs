using ClassScheduler.Domain.Common.ValueObjects;

namespace ClassScheduler.Domain.Institutions.Entities
{
    public class Subject
    {
        public int Id { get; private set; }
        public Name Name { get; private set; }
        public Institution Institution { get; private set; }

        public Subject(Name name, Institution institution)
        {
            ArgumentNullException.ThrowIfNull(institution);

            Name = name;
            Institution = institution;
        }

        public void SetName(Name name)
        {
            Name = name;
        }
    }
}
