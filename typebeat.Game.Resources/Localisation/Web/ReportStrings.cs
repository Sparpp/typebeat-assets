using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class ReportStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Report";

        /// <summary>
        /// "Report {0}"
        /// </summary>
        public static LocalisableString UserTitle(LocalisableString username) => new TranslatableString(getKey(@"user_title"), @"Report {0}", username);

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
