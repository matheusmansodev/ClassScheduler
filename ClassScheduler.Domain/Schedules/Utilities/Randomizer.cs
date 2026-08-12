namespace ClassScheduler.Domain.Schedules.Utilities
{
    public sealed class Randomizer
    {
        public static List<T> Shuffle<T>(IEnumerable<T> items)
        {
            var array = items.ToArray();
            Random.Shared.Shuffle(array);

            return array.ToList();
        }
    }
}
