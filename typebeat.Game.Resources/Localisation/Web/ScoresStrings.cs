using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class ScoresStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Scores";

        /// <summary>
        /// "This score does not award pp"
        /// </summary>
        public static LocalisableString StatusNoPp => new TranslatableString(getKey(@"status_no_pp"), @"This score does not award pp");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
