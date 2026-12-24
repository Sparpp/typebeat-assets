using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class SortStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Sort";

        /// <summary>
        /// "Sort by"
        /// </summary>
        public static LocalisableString Default => new TranslatableString(getKey(@"default"), @"Sort by");

        /// <summary>
        /// "Recently active"
        /// </summary>
        public static LocalisableString LastVisit => new TranslatableString(getKey(@"last_visit"), @"Recently active");

        /// <summary>
        /// "Newest"
        /// </summary>
        public static LocalisableString New => new TranslatableString(getKey(@"new"), @"Newest");

        /// <summary>
        /// "Oldest"
        /// </summary>
        public static LocalisableString Old => new TranslatableString(getKey(@"old"), @"Oldest");

        /// <summary>
        /// "Rank"
        /// </summary>
        public static LocalisableString Rank => new TranslatableString(getKey(@"rank"), @"Rank");

        /// <summary>
        /// "Top"
        /// </summary>
        public static LocalisableString Top => new TranslatableString(getKey(@"top"), @"Top");

        /// <summary>
        /// "Username"
        /// </summary>
        public static LocalisableString Username => new TranslatableString(getKey(@"username"), @"Username");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
