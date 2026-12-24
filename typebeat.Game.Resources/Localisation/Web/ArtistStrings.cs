using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class ArtistStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Artist";

        /// <summary>
        /// "Length"
        /// </summary>
        public static LocalisableString TracklistLength => new TranslatableString(getKey(@"tracklist_length"), @"Length");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
