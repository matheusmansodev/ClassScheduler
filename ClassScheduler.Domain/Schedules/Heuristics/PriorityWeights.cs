namespace ClassScheduler.Domain.Schedules.Heuristics
{
    public static class PriorityWeights
    {
        public const int LowAvailability = 10;
        public const int MediumAvailability = 20;
        public const int HighAvailability = 40;
        public const int CriticalAvailability = 80;

        public const int DailyLimit = 30;

        public const int RequiresConsecutiveLessons = 20;
    }
}
