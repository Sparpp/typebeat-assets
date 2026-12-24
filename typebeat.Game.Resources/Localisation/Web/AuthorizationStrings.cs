using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class AuthorizationStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Authorization";

        /// <summary>
        /// "Commenting is currently disabled."
        /// </summary>
        public static LocalisableString CommentStoreDisabled => new TranslatableString(getKey(@"comment_store_disabled"), @"Commenting is currently disabled.");

        /// <summary>
        /// "Sign in to continue."
        /// </summary>
        public static LocalisableString RequireLogin => new TranslatableString(getKey(@"require_login"), @"Sign in to continue.");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
