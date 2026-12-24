using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class PageTitleStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.PageTitle";

        /// <summary>
        /// "Beatmap listing"
        /// </summary>
        public static LocalisableString MainBeatmapsetsControllerIndex => new TranslatableString(getKey(@"main_beatmapsets_controller_index"), @"Beatmap listing");

        /// <summary>
        /// "Beatmap info"
        /// </summary>
        public static LocalisableString MainBeatmapsetsControllerShow => new TranslatableString(getKey(@"main_beatmapsets_controller_show"), @"Beatmap info");

        /// <summary>
        /// "Dashboard"
        /// </summary>
        public static LocalisableString MainHomeControllerIndex => new TranslatableString(getKey(@"main_home_controller_index"), @"Dashboard");

        /// <summary>
        /// "Player info"
        /// </summary>
        public static LocalisableString MainUsersControllerDefault => new TranslatableString(getKey(@"main_users_controller_default"), @"Player info");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
