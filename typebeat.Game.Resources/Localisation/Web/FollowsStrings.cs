using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class FollowsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Follows";

        /// <summary>
        /// "Mapping subscribers"
        /// </summary>
        public static LocalisableString MappingFollowers => new TranslatableString(getKey(@"mapping_followers"), @"Mapping subscribers");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
