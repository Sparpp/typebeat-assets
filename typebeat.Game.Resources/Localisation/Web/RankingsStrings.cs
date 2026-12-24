using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class RankingsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Rankings";

        /// <summary>
        /// "Participants"
        /// </summary>
        public static LocalisableString SpotlightParticipants => new TranslatableString(getKey(@"spotlight_participants"), @"Participants");

        /// <summary>
        /// "Performance"
        /// </summary>
        public static LocalisableString StatPerformance => new TranslatableString(getKey(@"stat_performance"), @"Performance");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
