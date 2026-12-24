using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class LayoutStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Layout";

        /// <summary>
        /// "Info"
        /// </summary>
        public static LocalisableString HeaderBeatmapsetsShow => new TranslatableString(getKey(@"header_beatmapsets_show"), @"Info");

        /// <summary>
        /// "Modding"
        /// </summary>
        public static LocalisableString HeaderUsersModding => new TranslatableString(getKey(@"header_users_modding"), @"Modding");

        /// <summary>
        /// "Info"
        /// </summary>
        public static LocalisableString HeaderUsersShow => new TranslatableString(getKey(@"header_users_show"), @"Info");

        /// <summary>
        /// "Forgot your password?"
        /// </summary>
        public static LocalisableString PopupLoginLoginForgot => new TranslatableString(getKey(@"popup_login_login_forgot"), @"Forgot your password?");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
