using ClassScheduler.Domain.Common.ValueObjects;

namespace ClassScheduler.Domain.Institutions.Entities
{
    public class Instructor
    {
        public int Id { get; private set; }
        public Name Name { get; private set; }
        public Name LastName { get; private set; }
        public Institution Institution { get; private set; }

        public Instructor(Name name, Name lastName, Institution institution)
        {
            ArgumentNullException.ThrowIfNull(institution);

            Name = name;
            LastName = lastName;
            Institution = institution;
        }

        public void SetName(Name name)
        {
            Name = name;
        }

        public void SetLastName(Name lastName)
        {
            LastName = lastName;
        }
    }
}
