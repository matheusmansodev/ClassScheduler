using ClassScheduler.Domain.Common.ValueObjects;

namespace ClassScheduler.Domain.Institutions.Entities
{
    public class Institution
    {
        public int Id { get; private set; }
        public Name Name { get; private set; }

        public Institution(Name name)
        {
            Name = name;
        }

        public void SetName(Name name)
        {
            Name = name;
        }
    }
}
