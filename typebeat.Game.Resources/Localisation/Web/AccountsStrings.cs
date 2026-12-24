using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class AccountsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Accounts";

        /// <summary>
        /// "Notifications"
        /// </summary>
        public static LocalisableString NotificationsTitle => new TranslatableString(getKey(@"notifications_title"), @"Notifications");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
