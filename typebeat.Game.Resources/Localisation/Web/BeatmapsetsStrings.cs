using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class BeatmapsetsStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Beatmapsets";

        /// <summary>
        /// "You can't download this beatmap set right now."
        /// </summary>
        public static LocalisableString AvailabilityDisabled => new TranslatableString(getKey(@"availability_disabled"), @"You can't download this beatmap set right now.");

        /// <summary>
        /// "Find out more"
        /// </summary>
        public static LocalisableString AvailabilityMoreInfo => new TranslatableString(getKey(@"availability_more_info"), @"Find out more");

        /// <summary>
        /// "Some content in this beatmap set was taken down at the request of its creator or a rights holder."
        /// </summary>
        public static LocalisableString AvailabilityPartsRemoved => new TranslatableString(getKey(@"availability_parts_removed"), @"Some content in this beatmap set was taken down at the request of its creator or a rights holder.");

        /// <summary>
        /// "You have reached the download limit. Please try again later."
        /// </summary>
        public static LocalisableString DownloadLimitExceeded => new TranslatableString(getKey(@"download_limit_exceeded"), @"You have reached the download limit. Please try again later.");

        /// <summary>
        /// "Explicit"
        /// </summary>
        public static LocalisableString NsfwBadgeLabel => new TranslatableString(getKey(@"nsfw_badge_label"), @"Explicit");

        /// <summary>
        /// "Download"
        /// </summary>
        public static LocalisableString PanelDownloadAll => new TranslatableString(getKey(@"panel_download_all"), @"Download");

        /// <summary>
        /// "Download, skip video"
        /// </summary>
        public static LocalisableString PanelDownloadNoVideo => new TranslatableString(getKey(@"panel_download_no_video"), @"Download, skip video");

        /// <summary>
        /// "Download, include video"
        /// </summary>
        public static LocalisableString PanelDownloadVideo => new TranslatableString(getKey(@"panel_download_video"), @"Download, include video");

        /// <summary>
        /// "by {0}"
        /// </summary>
        public static LocalisableString ShowDetailsByArtist(LocalisableString artist) => new TranslatableString(getKey(@"show_details_by_artist"), @"by {0}", artist);

        /// <summary>
        /// "Download"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadDefault => new TranslatableString(getKey(@"show_details_download_default"), @"Download");

        /// <summary>
        /// "without video"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadNoVideo => new TranslatableString(getKey(@"show_details_download_no_video"), @"without video");

        /// <summary>
        /// "with video"
        /// </summary>
        public static LocalisableString ShowDetailsDownloadVideo => new TranslatableString(getKey(@"show_details_download_video"), @"with video");

        /// <summary>
        /// "Add to favourites"
        /// </summary>
        public static LocalisableString ShowDetailsFavourite => new TranslatableString(getKey(@"show_details_favourite"), @"Add to favourites");

        /// <summary>
        /// "Sign in to add this beatmap set to your favourites"
        /// </summary>
        public static LocalisableString ShowDetailsFavouriteLogin => new TranslatableString(getKey(@"show_details_favourite_login"), @"Sign in to add this beatmap set to your favourites");

        /// <summary>
        /// "Beatmap by {0}"
        /// </summary>
        public static LocalisableString ShowDetailsMappedBy(LocalisableString mapper) => new TranslatableString(getKey(@"show_details_mapped_by"), @"Beatmap by {0}", mapper);

        /// <summary>
        /// "Remove from favourites"
        /// </summary>
        public static LocalisableString ShowDetailsUnfavourite => new TranslatableString(getKey(@"show_details_unfavourite"), @"Remove from favourites");

        /// <summary>
        /// "Description"
        /// </summary>
        public static LocalisableString ShowInfoDescription => new TranslatableString(getKey(@"show_info_description"), @"Description");

        /// <summary>
        /// "Genre"
        /// </summary>
        public static LocalisableString ShowInfoGenre => new TranslatableString(getKey(@"show_info_genre"), @"Genre");

        /// <summary>
        /// "Language"
        /// </summary>
        public static LocalisableString ShowInfoLanguage => new TranslatableString(getKey(@"show_info_language"), @"Language");

        /// <summary>
        /// "Mapper tags"
        /// </summary>
        public static LocalisableString ShowInfoMapperTags => new TranslatableString(getKey(@"show_info_mapper_tags"), @"Mapper tags");

        /// <summary>
        /// "Nominators"
        /// </summary>
        public static LocalisableString ShowInfoNominators => new TranslatableString(getKey(@"show_info_nominators"), @"Nominators");

        /// <summary>
        /// "Source"
        /// </summary>
        public static LocalisableString ShowInfoSource => new TranslatableString(getKey(@"show_info_source"), @"Source");

        /// <summary>
        /// "Success rate"
        /// </summary>
        public static LocalisableString ShowInfoSuccessRate => new TranslatableString(getKey(@"show_info_success_rate"), @"Success rate");

        /// <summary>
        /// "User tags"
        /// </summary>
        public static LocalisableString ShowInfoUserTags => new TranslatableString(getKey(@"show_info_user_tags"), @"User tags");

        /// <summary>
        /// "This beatmap has a video"
        /// </summary>
        public static LocalisableString ShowInfoVideo => new TranslatableString(getKey(@"show_info_video"), @"This beatmap has a video");

        /// <summary>
        /// "Accuracy"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersAccuracy => new TranslatableString(getKey(@"show_scoreboard_headers_accuracy"), @"Accuracy");

        /// <summary>
        /// "Max combo"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersCombo => new TranslatableString(getKey(@"show_scoreboard_headers_combo"), @"Max combo");

        /// <summary>
        /// "Mods"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersMods => new TranslatableString(getKey(@"show_scoreboard_headers_mods"), @"Mods");

        /// <summary>
        /// "Player"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersPlayer => new TranslatableString(getKey(@"show_scoreboard_headers_player"), @"Player");

        /// <summary>
        /// "Rank"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersRank => new TranslatableString(getKey(@"show_scoreboard_headers_rank"), @"Rank");

        /// <summary>
        /// "Score"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersScore => new TranslatableString(getKey(@"show_scoreboard_headers_score"), @"Score");

        /// <summary>
        /// "Total score"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersScoreTotal => new TranslatableString(getKey(@"show_scoreboard_headers_score_total"), @"Total score");

        /// <summary>
        /// "Time"
        /// </summary>
        public static LocalisableString ShowScoreboardHeadersTime => new TranslatableString(getKey(@"show_scoreboard_headers_time"), @"Time");

        /// <summary>
        /// "pp"
        /// </summary>
        public static LocalisableString ShowScoreboardHeaderspp => new TranslatableString(getKey(@"show_scoreboard_headerspp"), @"pp");

        /// <summary>
        /// "Nobody in your country has a score on this map so far."
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresCountry => new TranslatableString(getKey(@"show_scoreboard_no_scores_country"), @"Nobody in your country has a score on this map so far.");

        /// <summary>
        /// "Your friends haven't set any scores on this map so far."
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresFriend => new TranslatableString(getKey(@"show_scoreboard_no_scores_friend"), @"Your friends haven't set any scores on this map so far.");

        /// <summary>
        /// "No scores yet. Be the first to set one."
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresGlobal => new TranslatableString(getKey(@"show_scoreboard_no_scores_global"), @"No scores yet. Be the first to set one.");

        /// <summary>
        /// "Nobody on your team has a score on this map so far."
        /// </summary>
        public static LocalisableString ShowScoreboardNoScoresTeam => new TranslatableString(getKey(@"show_scoreboard_no_scores_team"), @"Nobody on your team has a score on this map so far.");

        /// <summary>
        /// "Accuracy"
        /// </summary>
        public static LocalisableString ShowStatsAccuracy => new TranslatableString(getKey(@"show_stats_accuracy"), @"Accuracy");

        /// <summary>
        /// "Approach rate"
        /// </summary>
        public static LocalisableString ShowStatsAr => new TranslatableString(getKey(@"show_stats_ar"), @"Approach rate");

        /// <summary>
        /// "BPM"
        /// </summary>
        public static LocalisableString ShowStatsBpm => new TranslatableString(getKey(@"show_stats_bpm"), @"BPM");

        /// <summary>
        /// "Circle size"
        /// </summary>
        public static LocalisableString ShowStatsCs => new TranslatableString(getKey(@"show_stats_cs"), @"Circle size");

        /// <summary>
        /// "HP drain"
        /// </summary>
        public static LocalisableString ShowStatsDrain => new TranslatableString(getKey(@"show_stats_drain"), @"HP drain");

        /// <summary>
        /// "Favourites"
        /// </summary>
        public static LocalisableString ShowStatsFavourites => new TranslatableString(getKey(@"show_stats_favourites"), @"Favourites");

        /// <summary>
        /// "Not favourited by anyone yet"
        /// </summary>
        public static LocalisableString ShowStatsNoFavourites => new TranslatableString(getKey(@"show_stats_no_favourites"), @"Not favourited by anyone yet");

        /// <summary>
        /// "Play count"
        /// </summary>
        public static LocalisableString ShowStatsPlaycount => new TranslatableString(getKey(@"show_stats_playcount"), @"Play count");

        /// <summary>
        /// "Rating spread"
        /// </summary>
        public static LocalisableString ShowStatsRatingSpread => new TranslatableString(getKey(@"show_stats_rating_spread"), @"Rating spread");

        /// <summary>
        /// "Star rating"
        /// </summary>
        public static LocalisableString ShowStatsStars => new TranslatableString(getKey(@"show_stats_stars"), @"Star rating");

        /// <summary>
        /// "Playable length: {0}"
        /// </summary>
        public static LocalisableString ShowStatsTotalLength(LocalisableString hitLength) => new TranslatableString(getKey(@"show_stats_total_length"), @"Playable length: {0}", hitLength);

        /// <summary>
        /// "User rating"
        /// </summary>
        public static LocalisableString ShowStatsUserRating => new TranslatableString(getKey(@"show_stats_user_rating"), @"User rating");

        /// <summary>
        /// "Approved"
        /// </summary>
        public static LocalisableString ShowStatusApproved => new TranslatableString(getKey(@"show_status_approved"), @"Approved");

        /// <summary>
        /// "Graveyard"
        /// </summary>
        public static LocalisableString ShowStatusGraveyard => new TranslatableString(getKey(@"show_status_graveyard"), @"Graveyard");

        /// <summary>
        /// "Pending"
        /// </summary>
        public static LocalisableString ShowStatusPending => new TranslatableString(getKey(@"show_status_pending"), @"Pending");

        /// <summary>
        /// "Qualified"
        /// </summary>
        public static LocalisableString ShowStatusQualified => new TranslatableString(getKey(@"show_status_qualified"), @"Qualified");

        /// <summary>
        /// "Ranked"
        /// </summary>
        public static LocalisableString ShowStatusRanked => new TranslatableString(getKey(@"show_status_ranked"), @"Ranked");

        /// <summary>
        /// "WIP"
        /// </summary>
        public static LocalisableString ShowStatusWip => new TranslatableString(getKey(@"show_status_wip"), @"WIP");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
