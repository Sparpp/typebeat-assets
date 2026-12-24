using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class BeatmapDiscussionsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.BeatmapDiscussions";

        /// <summary>
        /// "Status"
        /// </summary>
        public static LocalisableString IndexFormBeatmapsetStatusDefault => new TranslatableString(getKey(@"index_form_beatmapset_status_default"), @"Status");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
