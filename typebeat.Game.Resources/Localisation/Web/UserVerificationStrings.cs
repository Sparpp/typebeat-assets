using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class UserVerificationStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.UserVerification";

        /// <summary>
        /// "If you can't find the email, check your spam folder."
        /// </summary>
        public static LocalisableString BoxInfoCheckSpam => new TranslatableString(getKey(@"box_info_check_spam"), @"If you can't find the email, check your spam folder.");

        /// <summary>
        /// "sign out"
        /// </summary>
        public static LocalisableString BoxInfoLogoutLink => new TranslatableString(getKey(@"box_info_logout_link"), @"sign out");

        /// <summary>
        /// "account recovery steps"
        /// </summary>
        public static LocalisableString BoxInfoRecoverLink => new TranslatableString(getKey(@"box_info_recover_link"), @"account recovery steps");

        /// <summary>
        /// "request a new code"
        /// </summary>
        public static LocalisableString BoxInfoReissueLink => new TranslatableString(getKey(@"box_info_reissue_link"), @"request a new code");

        /// <summary>
        /// "Type the code shown in your authenticator app"
        /// </summary>
        public static LocalisableString BoxTotpHeading => new TranslatableString(getKey(@"box_totp_heading"), @"Type the code shown in your authenticator app");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
