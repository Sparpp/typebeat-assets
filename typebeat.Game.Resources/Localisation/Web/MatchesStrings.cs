using osu.Framework.Localisation;

namespace typebeat.Game.Resources.Localisation.Web
{
    public static class MatchesStrings
    {
        private const string prefix = @"typebeat.Game.Resources.Localisation.Web.Matches";

        /// <summary>
        /// "Combo"
        /// </summary>
        public static LocalisableString MatchScoreStatsCombo => new TranslatableString(getKey(@"match_score_stats_combo"), @"Combo");

        /// <summary>
        /// "Head to head"
        /// </summary>
        public static LocalisableString MatchTeamTypesHeadToHead => new TranslatableString(getKey(@"match_team_types_head_to_head"), @"Head to head");

        /// <summary>
        /// "Team versus"
        /// </summary>
        public static LocalisableString MatchTeamTypesTeamVersus => new TranslatableString(getKey(@"match_team_types_team_versus"), @"Team versus");

        private static string getKey(string key) => $@"{prefix}:{key}";
    }
}
