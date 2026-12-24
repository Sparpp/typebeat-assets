using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class CommonStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Common";

        /// <summary>
        /// ", and "
        /// </summary>
        public static LocalisableString ArrayAndLastWordConnector => new TranslatableString(getKey(@"array_and_last_word_connector"), @", and ");

        /// <summary>
        /// " and "
        /// </summary>
        public static LocalisableString ArrayAndTwoWordsConnector => new TranslatableString(getKey(@"array_and_two_words_connector"), @" and ");

        /// <summary>
        /// ", "
        /// </summary>
        public static LocalisableString ArrayAndWordsConnector => new TranslatableString(getKey(@"array_and_words_connector"), @", ");

        /// <summary>
        /// "Return to where you were"
        /// </summary>
        public static LocalisableString ButtonsBackToPrevious => new TranslatableString(getKey(@"buttons_back_to_previous"), @"Return to where you were");

        /// <summary>
        /// "Scroll to top"
        /// </summary>
        public static LocalisableString ButtonsBackToTop => new TranslatableString(getKey(@"buttons_back_to_top"), @"Scroll to top");

        /// <summary>
        /// "Cancel"
        /// </summary>
        public static LocalisableString ButtonsCancel => new TranslatableString(getKey(@"buttons_cancel"), @"Cancel");

        /// <summary>
        /// "Clear"
        /// </summary>
        public static LocalisableString ButtonsClear => new TranslatableString(getKey(@"buttons_clear"), @"Clear");

        /// <summary>
        /// "Collapse"
        /// </summary>
        public static LocalisableString ButtonsCollapse => new TranslatableString(getKey(@"buttons_collapse"), @"Collapse");

        /// <summary>
        /// "Delete"
        /// </summary>
        public static LocalisableString ButtonsDelete => new TranslatableString(getKey(@"buttons_delete"), @"Delete");

        /// <summary>
        /// "Edit"
        /// </summary>
        public static LocalisableString ButtonsEdit => new TranslatableString(getKey(@"buttons_edit"), @"Edit");

        /// <summary>
        /// "Expand"
        /// </summary>
        public static LocalisableString ButtonsExpand => new TranslatableString(getKey(@"buttons_expand"), @"Expand");

        /// <summary>
        /// "Hide"
        /// </summary>
        public static LocalisableString ButtonsHide => new TranslatableString(getKey(@"buttons_hide"), @"Hide");

        /// <summary>
        /// "Post"
        /// </summary>
        public static LocalisableString ButtonsPost => new TranslatableString(getKey(@"buttons_post"), @"Post");

        /// <summary>
        /// "Save"
        /// </summary>
        public static LocalisableString ButtonsSave => new TranslatableString(getKey(@"buttons_save"), @"Save");

        /// <summary>
        /// "Show more"
        /// </summary>
        public static LocalisableString ButtonsShowMore => new TranslatableString(getKey(@"buttons_show_more"), @"Show more");

        /// <summary>
        /// "Update"
        /// </summary>
        public static LocalisableString ButtonsUpdate => new TranslatableString(getKey(@"buttons_update"), @"Update");

        /// <summary>
        /// "{0} hr|{0} hrs"
        /// </summary>
        public static LocalisableString CountHours(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"count_hours"), @"{0} hr|{0} hrs", countDelimited), countDelimited, '|');

        /// <summary>
        /// "{0} min|{0} mins"
        /// </summary>
        public static LocalisableString CountMinutes(int countDelimited) => new PluralisableString(new TranslatableString(getKey(@"count_minutes"), @"{0} min|{0} mins", countDelimited), countDelimited, '|');

        /// <summary>
        /// "Keyboard"
        /// </summary>
        public static LocalisableString DeviceKeyboard => new TranslatableString(getKey(@"device_keyboard"), @"Keyboard");

        /// <summary>
        /// "Mouse"
        /// </summary>
        public static LocalisableString DeviceMouse => new TranslatableString(getKey(@"device_mouse"), @"Mouse");

        /// <summary>
        /// "Tablet"
        /// </summary>
        public static LocalisableString DeviceTablet => new TranslatableString(getKey(@"device_tablet"), @"Tablet");

        /// <summary>
        /// "Touch"
        /// </summary>
        public static LocalisableString DeviceTouch => new TranslatableString(getKey(@"device_touch"), @"Touch");

        /// <summary>
        /// "Search"
        /// </summary>
        public static LocalisableString InputSearch => new TranslatableString(getKey(@"input_search"), @"Search");

        /// <summary>
        /// "Next"
        /// </summary>
        public static LocalisableString PaginationNext => new TranslatableString(getKey(@"pagination_next"), @"Next");

        /// <summary>
        /// "Previous"
        /// </summary>
        public static LocalisableString PaginationPrevious => new TranslatableString(getKey(@"pagination_previous"), @"Previous");

        /// <summary>
        /// "just now"
        /// </summary>
        public static LocalisableString TimeNow => new TranslatableString(getKey(@"time_now"), @"just now");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
