using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class CommentsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Comments";

        /// <summary>
        /// "Nobody has commented yet."
        /// </summary>
        public static LocalisableString Empty => new TranslatableString(getKey(@"empty"), @"Nobody has commented yet.");

        /// <summary>
        /// "Log in to leave a comment"
        /// </summary>
        public static LocalisableString GuestButtonNew => new TranslatableString(getKey(@"guest_button_new"), @"Log in to leave a comment");

        /// <summary>
        /// "Write a comment"
        /// </summary>
        public static LocalisableString PlaceholderNew => new TranslatableString(getKey(@"placeholder_new"), @"Write a comment");

        /// <summary>
        /// "Comments"
        /// </summary>
        public static LocalisableString Title => new TranslatableString(getKey(@"title"), @"Comments");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
