using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class NotificationsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Notifications";

        /// <summary>
        /// "Private message"
        /// </summary>
        public static LocalisableString ItemChannelChannelDefault => new TranslatableString(getKey(@"item_channel_channel_default"), @"Private message");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
