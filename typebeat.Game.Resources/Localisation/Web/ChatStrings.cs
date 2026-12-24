using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class ChatStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Chat";

        /// <summary>
        /// "Announcements"
        /// </summary>
        public static LocalisableString ChannelsListTitleANNOUNCE => new TranslatableString(getKey(@"channels_list_title_announce"), @"Announcements");

        /// <summary>
        /// "Private messages"
        /// </summary>
        public static LocalisableString ChannelsListTitlePM => new TranslatableString(getKey(@"channels_list_title_pm"), @"Private messages");

        /// <summary>
        /// "Public channels"
        /// </summary>
        public static LocalisableString ChannelsListTitlePUBLIC => new TranslatableString(getKey(@"channels_list_title_public"), @"Public channels");

        /// <summary>
        /// "Team"
        /// </summary>
        public static LocalisableString ChannelsListTitleTEAM => new TranslatableString(getKey(@"channels_list_title_team"), @"Team");

        /// <summary>
        /// "Write a message"
        /// </summary>
        public static LocalisableString InputPlaceholder => new TranslatableString(getKey(@"input_placeholder"), @"Write a message");

        /// <summary>
        /// "Chatting in {0}"
        /// </summary>
        public static LocalisableString TalkingIn(LocalisableString channel) => new TranslatableString(getKey(@"talking_in"), @"Chatting in {0}", channel);

        /// <summary>
        /// "Chatting with {0}"
        /// </summary>
        public static LocalisableString TalkingWith(LocalisableString name) => new TranslatableString(getKey(@"talking_with"), @"Chatting with {0}", name);

        /// <summary>
        /// "Chat"
        /// </summary>
        public static LocalisableString TitleCompact => new TranslatableString(getKey(@"title_compact"), @"Chat");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
