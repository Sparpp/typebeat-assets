using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class FriendsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Friends";

        /// <summary>
        /// "Add friend"
        /// </summary>
        public static LocalisableString ButtonsAdd => new TranslatableString(getKey(@"buttons_add"), @"Add friend");

        /// <summary>
        /// "You can't add yourself"
        /// </summary>
        public static LocalisableString ButtonsDisabled => new TranslatableString(getKey(@"buttons_disabled"), @"You can't add yourself");

        /// <summary>
        /// "Remove friend"
        /// </summary>
        public static LocalisableString ButtonsRemove => new TranslatableString(getKey(@"buttons_remove"), @"Remove friend");

        /// <summary>
        /// "Friends"
        /// </summary>
        public static LocalisableString TitleCompact => new TranslatableString(getKey(@"title_compact"), @"Friends");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
