using System.Collections.Generic;
using Newtonsoft.Json;

namespace TumblThree.Applications.DataModels.Twitter.TwitterUser
{
    public class TwitterUser
    {
        [JsonProperty("data")]
        public Data2 Data { get; set; }

        [JsonProperty("errors", NullValueHandling = NullValueHandling.Ignore)]
        private List<Error> _errors { get; set; }

        [JsonProperty("errors_", NullValueHandling = NullValueHandling.Ignore)]
        public List<Error> Errors {
            get {
                if (_errors is null && Data?.User is null)
                {
                    _errors = new List<Error>() { new Error() { Code = 63, Message = "This account doesn’t exist" } };
                }
                return _errors;
            }
        }
    }

    public class ErrorLocation
    {
        [JsonProperty("line")]
        public int Line { get; set; }

        [JsonProperty("column")]
        public int Column { get; set; }
    }

    public class Tracing
    {
        [JsonProperty("trace_id")]
        public string TraceId { get; set; }
    }

    public class Extensions
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("tracing")]
        public Tracing Tracing { get; set; }
    }

    public class Error
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("path")]
        public List<string> Path { get; }

        [JsonProperty("locations")]
        public List<ErrorLocation> Locations { get; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("tracing")]
        public Tracing Tracing { get; set; }

        [JsonProperty("extensions")]
        public Extensions Extensions { get; set; }
    }

    public class AffiliatesHighlightedLabel
    {
    }

    public class Description
    {
        [JsonProperty("urls")]
        public List<Url2> Urls { get; }
    }

    public class Entities
    {
        [JsonProperty("description")]
        public Description Description { get; set; }

        [JsonProperty("url")]
        public Url Url { get; set; }
    }

    public class Entity
    {
        [JsonProperty("fromIndex")]
        public int FromIndex { get; set; }

        [JsonProperty("toIndex")]
        public int ToIndex { get; set; }

        [JsonProperty("ref")]
        public Ref Ref { get; set; }
    }

    public class Ref
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("urlType")]
        public string UrlType { get; set; }
    }

    public class Url
    {
        [JsonProperty("urls")]
        public List<Url2> Urls { get; }
    }

    public class Url2
    {
        [JsonProperty("display_url")]
        public string DisplayUrl { get; set; }

        [JsonProperty("expanded_url")]
        public string ExpandedUrl { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("indices")]
        public List<int> Indices { get; }
    }

    public class Rgb
    {
        [JsonProperty("blue")]
        public int Blue { get; set; }

        [JsonProperty("green")]
        public int Green { get; set; }

        [JsonProperty("red")]
        public int Red { get; set; }
    }

    public class Palette
    {
        [JsonProperty("percentage")]
        public double Percentage { get; set; }

        [JsonProperty("rgb")]
        public Rgb Rgb { get; set; }
    }

    public class Ok
    {
        [JsonProperty("palette")]
        public List<Palette> Palette { get; }
    }

    public class R
    {
        [JsonProperty("ok")]
        public Ok Ok { get; set; }
    }

    public class MediaColor
    {
        [JsonProperty("r")]
        public R R { get; set; }
    }

    public class ProfileBannerExtensions
    {
        [JsonProperty("mediaColor")]
        public MediaColor MediaColor { get; set; }
    }

    public class ProfileImageExtensions
    {
        [JsonProperty("mediaColor")]
        public MediaColor MediaColor { get; set; }
    }

    public class Legacy
    {
        [JsonProperty("blocked_by", NullValueHandling = NullValueHandling.Ignore)]
        public bool BlockedBy { get; set; }

        [JsonProperty("blocking", NullValueHandling = NullValueHandling.Ignore)]
        public bool Blocking { get; set; }

        [JsonProperty("can_dm", NullValueHandling = NullValueHandling.Ignore)]
        public bool CanDm { get; set; }

        [JsonProperty("can_media_tag", NullValueHandling = NullValueHandling.Ignore)]
        public bool CanMediaTag { get; set; }

        [JsonProperty("created_at", NullValueHandling = NullValueHandling.Ignore)]
        public string CreatedAt { get; set; }

        [JsonProperty("default_profile")]
        public bool DefaultProfile { get; set; }

        [JsonProperty("default_profile_image")]
        public bool DefaultProfileImage { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("entities")]
        public Entities Entities { get; set; }

        [JsonProperty("fast_followers_count")]
        public int FastFollowersCount { get; set; }

        [JsonProperty("favourites_count")]
        public int FavouritesCount { get; set; }

        [JsonProperty("follow_request_sent")]
        public bool FollowRequestSent { get; set; }

        [JsonProperty("followed_by", NullValueHandling = NullValueHandling.Ignore)]
        public bool FollowedBy { get; set; }

        [JsonProperty("followers_count")]
        public int FollowersCount { get; set; }

        [JsonProperty("following", NullValueHandling = NullValueHandling.Ignore)]
        public bool Following { get; set; }

        [JsonProperty("friends_count")]
        public int FriendsCount { get; set; }

        [JsonProperty("has_custom_timelines")]
        public bool HasCustomTimelines { get; set; }

        [JsonProperty("is_translator")]
        public bool IsTranslator { get; set; }

        [JsonProperty("listed_count")]
        public int ListedCount { get; set; }

        [JsonProperty("location", NullValueHandling = NullValueHandling.Ignore)]
        public string Location { get; set; }

        [JsonProperty("media_count")]
        public int MediaCount { get; set; }

        [JsonProperty("muting", NullValueHandling = NullValueHandling.Ignore)]
        public bool Muting { get; set; }

        [JsonProperty("name", NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty("needs_phone_verification", NullValueHandling = NullValueHandling.Ignore)]
        public bool NeedsPhoneVerification { get; set; }

        [JsonProperty("normal_followers_count")]
        public int NormalFollowersCount { get; set; }

        [JsonProperty("notifications")]
        public bool Notifications { get; set; }

        [JsonProperty("pinned_tweet_ids_str")]
        public List<string> PinnedTweetIdsStr { get; }

        [JsonProperty("possibly_sensitive")]
        public bool PossiblySensitive { get; set; }

        [JsonProperty("profile_banner_extensions", NullValueHandling = NullValueHandling.Ignore)]
        public ProfileBannerExtensions ProfileBannerExtensions { get; set; }

        [JsonProperty("profile_banner_url")]
        public string ProfileBannerUrl { get; set; }

        [JsonProperty("profile_image_extensions", NullValueHandling = NullValueHandling.Ignore)]
        public ProfileImageExtensions ProfileImageExtensions { get; set; }

        [JsonProperty("profile_image_url_https", NullValueHandling = NullValueHandling.Ignore)]
        public string ProfileImageUrlHttps { get; set; }

        [JsonProperty("profile_interstitial_type")]
        public string ProfileInterstitialType { get; set; }

        [JsonProperty("protected", NullValueHandling = NullValueHandling.Ignore)]
        public bool Protected { get; set; }

        [JsonProperty("screen_name", NullValueHandling = NullValueHandling.Ignore)]
        public string ScreenName { get; set; }

        [JsonProperty("statuses_count")]
        public int StatusesCount { get; set; }

        [JsonProperty("time_zone", NullValueHandling = NullValueHandling.Ignore)]
        public string TimeZone { get; set; }

        [JsonProperty("translator_type")]
        public string TranslatorType { get; set; }

        [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
        public string Url { get; set; }

        [JsonProperty("utc_offset")]
        public int UtcOffset { get; set; }

        [JsonProperty("verified", NullValueHandling = NullValueHandling.Ignore)]
        public bool Verified { get; set; }

        [JsonProperty("want_retweets")]
        public bool WantRetweets { get; set; }

        [JsonProperty("withheld_description", NullValueHandling = NullValueHandling.Ignore)]
        public string WithheldDescription { get; set; }

        [JsonProperty("withheld_in_countries", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> WithheldInCountries { get; }

        [JsonProperty("withheld_scope", NullValueHandling = NullValueHandling.Ignore)]
        public string WithheldScope { get; set; }
    }

    public class LegacyExtendedProfile
    {
    }

    public class VerificationInfo
    {
        [JsonProperty("is_identity_verified")]
        public bool IsIdentityVerified { get; set; }
    }

    public class BusinessAccount
    {
    }

    public class HighlightsInfo
    {
        [JsonProperty("can_highlight_tweets")]
        public bool CanHighlightTweets { get; set; }

        [JsonProperty("highlighted_tweets")]
        public string HighlightedTweets { get; set; }
    }

    public class Avatar
    {
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; }
    }

    public class Core
    {
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("screen_name")]
        public string ScreenName { get; set; }
    }

    public class DmPermissions
    {
        [JsonProperty("can_dm")]
        public bool CanDm { get; set; }
    }

    public class GrokTranslatedBioWithAvailability
    {
        [JsonProperty("is_available")]
        public bool IsAvailable { get; set; }
    }

    public class UserLocation
    {
        [JsonProperty("location")]
        public string Location { get; set; }
    }

    public class MediaPermissions
    {
        [JsonProperty("can_media_tag")]
        public bool CanMediaTag { get; set; }
    }

    public class Privacy
    {
        [JsonProperty("protected")]
        public bool Protected { get; set; }
    }

    public class ProfileBio
    {
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class RelationshipPerspectives
    {
        [JsonProperty("blocked_by")]
        public bool BlockedBy { get; set; }

        [JsonProperty("blocking")]
        public bool Blocking { get; set; }

        [JsonProperty("followed_by")]
        public bool FollowedBy { get; set; }

        [JsonProperty("following")]
        public bool Following { get; set; }

        [JsonProperty("live_following")]
        public bool LiveFollowing { get; set; }

        [JsonProperty("muting")]
        public bool Muting { get; set; }
    }

    public class Verification
    {
        [JsonProperty("verified")]
        public bool Verified { get; set; }
    }

    public class Result
    {
        [JsonProperty("__typename")]
        public string Typename { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("rest_id")]
        public string RestId { get; set; }

        [JsonProperty("affiliates_highlighted_label")]
        public AffiliatesHighlightedLabel AffiliatesHighlightedLabel { get; set; }

        [JsonProperty("avatar", NullValueHandling = NullValueHandling.Ignore)]
        public Avatar Avatar { get; set; }

        [JsonProperty("business_account")]
        public BusinessAccount BusinessAccount { get; set; }

        [JsonProperty("core", NullValueHandling = NullValueHandling.Ignore)]
        public Core Core { get; set; }

        [JsonProperty("creator_subscriptions_count")]
        public int CreatorSubscriptionsCount { get; set; }

        [JsonProperty("dm_permissions", NullValueHandling = NullValueHandling.Ignore)]
        public DmPermissions DmPermissions { get; set; }

        [JsonProperty("follow_request_sent", NullValueHandling = NullValueHandling.Ignore)]
        public bool FollowRequestSent { get; set; }

        [JsonProperty("grok_translated_bio_with_availability", NullValueHandling = NullValueHandling.Ignore)]
        public GrokTranslatedBioWithAvailability GrokTranslatedBioWithAvailability { get; set; }

        [JsonProperty("has_graduated_access")]
        public bool HasGraduatedAccess { get; set; }

        [JsonProperty("has_hidden_subscriptions_on_profile", NullValueHandling = NullValueHandling.Ignore)]
        public bool HasHiddenSubscriptionsOnProfile { get; set; }

        [JsonProperty("highlights_info")]
        public HighlightsInfo HighlightsInfo { get; set; }

        [JsonProperty("is_blue_verified")]
        public bool IsBlueVerified { get; set; }

        [JsonProperty("is_profile_translatable")]
        public bool IsProfileTranslatable { get; set; }

        [JsonProperty("legacy")]
        public Legacy Legacy { get; set; }

        [JsonProperty("legacy_extended_profile")]
        public LegacyExtendedProfile LegacyExtendedProfile { get; set; }

        [JsonProperty("location", NullValueHandling = NullValueHandling.Ignore)]
        public UserLocation Location { get; set; }

        [JsonProperty("media_permissions", NullValueHandling = NullValueHandling.Ignore)]
        public MediaPermissions MediaPermissions { get; set; }

        [JsonProperty("parody_commentary_fan_label", NullValueHandling = NullValueHandling.Ignore)]
        public string ParodyCommentaryFanLabel { get; set; }

        [JsonProperty("premium_gifting_eligible", NullValueHandling = NullValueHandling.Ignore)]
        public bool PremiumGiftingEligible { get; set; }

        [JsonProperty("privacy", NullValueHandling = NullValueHandling.Ignore)]
        public Privacy privacy { get; set; }

        [JsonProperty("profile_bio", NullValueHandling = NullValueHandling.Ignore)]
        public ProfileBio ProfileBio { get; set; }

        [JsonProperty("profile_description_language")]
        public string ProfileDescriptionLanguage { get; set; }

        [JsonProperty("profile_image_shape")]
        public string ProfileImageShape { get; set; }

        [JsonProperty("profile_sort_enabled", NullValueHandling = NullValueHandling.Ignore)]
        public bool ProfileSortEnabled { get; set; }

        [JsonProperty("relationship_perspectives", NullValueHandling = NullValueHandling.Ignore)]
        public RelationshipPerspectives RelationshipPerspectives { get; set; }

        [JsonProperty("super_follow_eligible", NullValueHandling = NullValueHandling.Ignore)]
        public bool SuperFollowEligible { get; set; }

        [JsonProperty("super_followed_by", NullValueHandling = NullValueHandling.Ignore)]
        public bool SuperFollowedBy { get; set; }

        [JsonProperty("super_following", NullValueHandling = NullValueHandling.Ignore)]
        public bool SuperFollowing { get; set; }

        [JsonProperty("user_seed_tweet_count", NullValueHandling = NullValueHandling.Ignore)]
        public int UserSeedTweetCount { get; set; }

        [JsonProperty("verification", NullValueHandling = NullValueHandling.Ignore)]
        public Verification Verification { get; set; }

        [JsonProperty("verification_info")]
        public VerificationInfo VerificationInfo { get; set; }

        // obsolete

        [JsonProperty("smart_blocked_by", NullValueHandling = NullValueHandling.Ignore)]
        public bool SmartBlockedBy { get; set; }

        [JsonProperty("smart_blocking", NullValueHandling = NullValueHandling.Ignore)]
        public bool SmartBlocking { get; set; }

        // UnavailableMessage

        [JsonProperty("unavailable_message")]
        public UnavailableMessage UnavailableMessage { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }
    }

    public class UnavailableMessage
    {
        [JsonProperty("rtl")]
        public bool Rtl { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("entities")]
        public List<Entity> Entities { get; } = new List<Entity>();
    }

    public class Data2
    {
        [JsonProperty("user")]
        private User Data { get; set; }

        [JsonIgnore]
        public Result User => Data?.Result;
    }

    public class User
    {
        [JsonProperty("result")]
        public Result Result { get; set; }
    }
}
