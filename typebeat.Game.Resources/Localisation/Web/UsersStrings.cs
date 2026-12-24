using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class UsersStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Users";

        /// <summary>
        /// "Sign in"
        /// </summary>
        public static LocalisableString LoginButton => new TranslatableString(getKey(@"login_button"), @"Sign in");

        /// <summary>
        /// "Password"
        /// </summary>
        public static LocalisableString LoginPassword => new TranslatableString(getKey(@"login_password"), @"Password");

        /// <summary>
        /// "Username"
        /// </summary>
        public static LocalisableString LoginUsername => new TranslatableString(getKey(@"login_username"), @"Username");

        /// <summary>
        /// "Send report"
        /// </summary>
        public static LocalisableString ReportActionsSend => new TranslatableString(getKey(@"report_actions_send"), @"Send report");

        /// <summary>
        /// "Report"
        /// </summary>
        public static LocalisableString ReportButtonText => new TranslatableString(getKey(@"report_button_text"), @"Report");

        /// <summary>
        /// "Additional details"
        /// </summary>
        public static LocalisableString ReportComments => new TranslatableString(getKey(@"report_comments"), @"Additional details");

        /// <summary>
        /// "Insulting people"
        /// </summary>
        public static LocalisableString ReportOptionsInsults => new TranslatableString(getKey(@"report_options_insults"), @"Insulting people");

        /// <summary>
        /// "Nonsense"
        /// </summary>
        public static LocalisableString ReportOptionsNonsense => new TranslatableString(getKey(@"report_options_nonsense"), @"Nonsense");

        /// <summary>
        /// "Other"
        /// </summary>
        public static LocalisableString ReportOptionsOther => new TranslatableString(getKey(@"report_options_other"), @"Other");

        /// <summary>
        /// "Spam"
        /// </summary>
        public static LocalisableString ReportOptionsSpam => new TranslatableString(getKey(@"report_options_spam"), @"Spam");

        /// <summary>
        /// "Unwanted content"
        /// </summary>
        public static LocalisableString ReportOptionsUnwantedContent => new TranslatableString(getKey(@"report_options_unwanted_content"), @"Unwanted content");

        /// <summary>
        /// "Tell us anything that might help us look into this."
        /// </summary>
        public static LocalisableString ReportPlaceholder => new TranslatableString(getKey(@"report_placeholder"), @"Tell us anything that might help us look into this.");

        /// <summary>
        /// "Reason"
        /// </summary>
        public static LocalisableString ReportReason => new TranslatableString(getKey(@"report_reason"), @"Reason");

        /// <summary>
        /// "Your report has been received, thank you."
        /// </summary>
        public static LocalisableString ReportThanks => new TranslatableString(getKey(@"report_thanks"), @"Your report has been received, thank you.");

        /// <summary>
        /// "Collapse banner"
        /// </summary>
        public static LocalisableString ShowCoverTo0 => new TranslatableString(getKey(@"show_cover_to0"), @"Collapse banner");

        /// <summary>
        /// "Expand banner"
        /// </summary>
        public static LocalisableString ShowCoverTo1 => new TranslatableString(getKey(@"show_cover_to1"), @"Expand banner");

        /// <summary>
        /// "Longest daily streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeDailyStreakBest => new TranslatableString(getKey(@"show_daily_challenge_daily_streak_best"), @"Longest daily streak");

        /// <summary>
        /// "Daily streak right now"
        /// </summary>
        public static LocalisableString ShowDailyChallengeDailyStreakCurrent => new TranslatableString(getKey(@"show_daily_challenge_daily_streak_current"), @"Daily streak right now");

        /// <summary>
        /// "Total participation"
        /// </summary>
        public static LocalisableString ShowDailyChallengePlaycount => new TranslatableString(getKey(@"show_daily_challenge_playcount"), @"Total participation");

        /// <summary>
        /// "Daily challenge"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTitle => new TranslatableString(getKey(@"show_daily_challenge_title"), @"Daily challenge");

        /// <summary>
        /// "Finishes in the top 10%"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTop10pPlacements => new TranslatableString(getKey(@"show_daily_challenge_top10p_placements"), @"Finishes in the top 10%");

        /// <summary>
        /// "Finishes in the top 50%"
        /// </summary>
        public static LocalisableString ShowDailyChallengeTop50pPlacements => new TranslatableString(getKey(@"show_daily_challenge_top50p_placements"), @"Finishes in the top 50%");

        /// <summary>
        /// "Longest weekly streak"
        /// </summary>
        public static LocalisableString ShowDailyChallengeWeeklyStreakBest => new TranslatableString(getKey(@"show_daily_challenge_weekly_streak_best"), @"Longest weekly streak");

        /// <summary>
        /// "Weekly streak right now"
        /// </summary>
        public static LocalisableString ShowDailyChallengeWeeklyStreakCurrent => new TranslatableString(getKey(@"show_daily_challenge_weekly_streak_current"), @"Weekly streak right now");

        /// <summary>
        /// "Favourite beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsFavouriteTitle => new TranslatableString(getKey(@"show_extra_beatmaps_favourite_title"), @"Favourite beatmaps");

        /// <summary>
        /// "Graveyarded beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsGraveyardTitle => new TranslatableString(getKey(@"show_extra_beatmaps_graveyard_title"), @"Graveyarded beatmaps");

        /// <summary>
        /// "Pending beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsPendingTitle => new TranslatableString(getKey(@"show_extra_beatmaps_pending_title"), @"Pending beatmaps");

        /// <summary>
        /// "Ranked beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsRankedTitle => new TranslatableString(getKey(@"show_extra_beatmaps_ranked_title"), @"Ranked beatmaps");

        /// <summary>
        /// "Beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraBeatmapsTitle => new TranslatableString(getKey(@"show_extra_beatmaps_title"), @"Beatmaps");

        /// <summary>
        /// "Plays"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMonthlyPlaycountsCountLabel => new TranslatableString(getKey(@"show_extra_historical_monthly_playcounts_count_label"), @"Plays");

        /// <summary>
        /// "Play history"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMonthlyPlaycountsTitle => new TranslatableString(getKey(@"show_extra_historical_monthly_playcounts_title"), @"Play history");

        /// <summary>
        /// "Play count"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMostPlayedCount => new TranslatableString(getKey(@"show_extra_historical_most_played_count"), @"Play count");

        /// <summary>
        /// "Beatmaps played most often"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalMostPlayedTitle => new TranslatableString(getKey(@"show_extra_historical_most_played_title"), @"Beatmaps played most often");

        /// <summary>
        /// "Recent plays"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalRecentPlaysTitle => new TranslatableString(getKey(@"show_extra_historical_recent_plays_title"), @"Recent plays");

        /// <summary>
        /// "Replays watched"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalReplaysWatchedCountsCountLabel => new TranslatableString(getKey(@"show_extra_historical_replays_watched_counts_count_label"), @"Replays watched");

        /// <summary>
        /// "Replay watch history"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalReplaysWatchedCountsTitle => new TranslatableString(getKey(@"show_extra_historical_replays_watched_counts_title"), @"Replay watch history");

        /// <summary>
        /// "History"
        /// </summary>
        public static LocalisableString ShowExtraHistoricalTitle => new TranslatableString(getKey(@"show_extra_historical_title"), @"History");

        /// <summary>
        /// "Best performance"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksBestTitle => new TranslatableString(getKey(@"show_extra_top_ranks_best_title"), @"Best performance");

        /// <summary>
        /// "First place ranks"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksFirstTitle => new TranslatableString(getKey(@"show_extra_top_ranks_first_title"), @"First place ranks");

        /// <summary>
        /// "pp is only awarded on ranked beatmaps"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksNotRanked => new TranslatableString(getKey(@"show_extra_top_ranks_not_ranked"), @"pp is only awarded on ranked beatmaps");

        /// <summary>
        /// "Pinned scores"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksPinnedTitle => new TranslatableString(getKey(@"show_extra_top_ranks_pinned_title"), @"Pinned scores");

        /// <summary>
        /// "weighted {0}"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksPpWeight(LocalisableString percentage) => new TranslatableString(getKey(@"show_extra_top_ranks_pp_weight"), @"weighted {0}", percentage);

        /// <summary>
        /// "Ranks"
        /// </summary>
        public static LocalisableString ShowExtraTopRanksTitle => new TranslatableString(getKey(@"show_extra_top_ranks_title"), @"Ranks");

        /// <summary>
        /// "A member from day one"
        /// </summary>
        public static LocalisableString ShowFirstMembers => new TranslatableString(getKey(@"show_first_members"), @"A member from day one");

        /// <summary>
        /// "type!beat supporter"
        /// </summary>
        public static LocalisableString ShowIsSupporter => new TranslatableString(getKey(@"show_is_supporter"), @"type!beat supporter");

        /// <summary>
        /// "Online now"
        /// </summary>
        public static LocalisableString ShowLastvisitOnline => new TranslatableString(getKey(@"show_lastvisit_online"), @"Online now");

        /// <summary>
        /// "Country ranking"
        /// </summary>
        public static LocalisableString ShowRankCountrySimple => new TranslatableString(getKey(@"show_rank_country_simple"), @"Country ranking");

        /// <summary>
        /// "Global ranking"
        /// </summary>
        public static LocalisableString ShowRankGlobalSimple => new TranslatableString(getKey(@"show_rank_global_simple"), @"Global ranking");

        /// <summary>
        /// "Your scores are still saved, but they may take a while to appear on your profile and leaderboards."
        /// </summary>
        public static LocalisableString ShowScoreProcessingMessage => new TranslatableString(getKey(@"show_score_processing_message"), @"Your scores are still saved, but they may take a while to appear on your profile and leaderboards.");

        /// <summary>
        /// "Score processing is {0}."
        /// </summary>
        public static LocalisableString ShowScoreProcessingTitle(LocalisableString link) => new TranslatableString(getKey(@"show_score_processing_title"), @"Score processing is {0}.", link);

        /// <summary>
        /// "running behind"
        /// </summary>
        public static LocalisableString ShowScoreProcessingTitleLink => new TranslatableString(getKey(@"show_score_processing_title_link"), @"running behind");

        /// <summary>
        /// "Hit accuracy"
        /// </summary>
        public static LocalisableString ShowStatsHitAccuracy => new TranslatableString(getKey(@"show_stats_hit_accuracy"), @"Hit accuracy");

        /// <summary>
        /// "Average hits per play"
        /// </summary>
        public static LocalisableString ShowStatsHitsPerPlay => new TranslatableString(getKey(@"show_stats_hits_per_play"), @"Average hits per play");

        /// <summary>
        /// "Maximum combo"
        /// </summary>
        public static LocalisableString ShowStatsMaximumCombo => new TranslatableString(getKey(@"show_stats_maximum_combo"), @"Maximum combo");

        /// <summary>
        /// "Play count"
        /// </summary>
        public static LocalisableString ShowStatsPlayCount => new TranslatableString(getKey(@"show_stats_play_count"), @"Play count");

        /// <summary>
        /// "Time spent playing"
        /// </summary>
        public static LocalisableString ShowStatsPlayTime => new TranslatableString(getKey(@"show_stats_play_time"), @"Time spent playing");

        /// <summary>
        /// "Ranked score"
        /// </summary>
        public static LocalisableString ShowStatsRankedScore => new TranslatableString(getKey(@"show_stats_ranked_score"), @"Ranked score");

        /// <summary>
        /// "Replay views from other players"
        /// </summary>
        public static LocalisableString ShowStatsReplaysWatchedByOthers => new TranslatableString(getKey(@"show_stats_replays_watched_by_others"), @"Replay views from other players");

        /// <summary>
        /// "Total hits"
        /// </summary>
        public static LocalisableString ShowStatsTotalHits => new TranslatableString(getKey(@"show_stats_total_hits"), @"Total hits");

        /// <summary>
        /// "Total score"
        /// </summary>
        public static LocalisableString ShowStatsTotalScore => new TranslatableString(getKey(@"show_stats_total_score"), @"Total score");

        /// <summary>
        /// "All"
        /// </summary>
        public static LocalisableString StatusAll => new TranslatableString(getKey(@"status_all"), @"All");

        /// <summary>
        /// "Offline"
        /// </summary>
        public static LocalisableString StatusOffline => new TranslatableString(getKey(@"status_offline"), @"Offline");

        /// <summary>
        /// "Online"
        /// </summary>
        public static LocalisableString StatusOnline => new TranslatableString(getKey(@"status_online"), @"Online");

        /// <summary>
        /// "Brick"
        /// </summary>
        public static LocalisableString ViewModeBrick => new TranslatableString(getKey(@"view_mode_brick"), @"Brick");

        /// <summary>
        /// "Card"
        /// </summary>
        public static LocalisableString ViewModeCard => new TranslatableString(getKey(@"view_mode_card"), @"Card");

        /// <summary>
        /// "List"
        /// </summary>
        public static LocalisableString ViewModeList => new TranslatableString(getKey(@"view_mode_list"), @"List");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
