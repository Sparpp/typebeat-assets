using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class HomeStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Home";

        /// <summary>
        /// "Start typing to search"
        /// </summary>
        public static LocalisableString SearchPlaceholder => new TranslatableString(getKey(@"search_placeholder"), @"Start typing to search");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
