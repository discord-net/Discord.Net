using System;
using System.Collections.Generic;
using System.Linq;

namespace Discord.WebSocket
{
    internal static class SocketPresenceComparer
    {
        internal static bool AreEquivalent(SocketPresence left, SocketPresence right)
        {
            if (left.Status != right.Status || left.ActiveClients.Count != right.ActiveClients.Count ||
                !left.ActiveClients.All(right.ActiveClients.Contains) || left.Activities.Count != right.Activities.Count)
                return false;

            using var rightActivities = right.Activities.GetEnumerator();
            foreach (var activity in left.Activities)
            {
                if (!rightActivities.MoveNext() || !AreActivitiesEquivalent(activity, rightActivities.Current))
                    return false;
            }

            return !rightActivities.MoveNext();
        }

        private static bool AreActivitiesEquivalent(IActivity left, IActivity right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null || left.GetType() != right.GetType() ||
                left.Name != right.Name || left.Type != right.Type || left.Flags != right.Flags || left.Details != right.Details)
                return false;

            return (left, right) switch
            {
                (CustomStatusGame a, CustomStatusGame b) when left.GetType() == typeof(CustomStatusGame) =>
                    a.State == b.State && a.CreatedAt.EqualsExact(b.CreatedAt) && AreEmotesEquivalent(a.Emote, b.Emote),
                (SpotifyGame a, SpotifyGame b) when left.GetType() == typeof(SpotifyGame) => AreSpotifyGamesEquivalent(a, b),
                (RichGame a, RichGame b) when left.GetType() == typeof(RichGame) => AreRichGamesEquivalent(a, b),
                (StreamingGame a, StreamingGame b) when left.GetType() == typeof(StreamingGame) => a.Url == b.Url,
                (Game, Game) when left.GetType() == typeof(Game) => true,
                _ => false
            };
        }

        private static bool AreSpotifyGamesEquivalent(SpotifyGame left, SpotifyGame right)
            => AreSequencesEquivalent(left.Artists, right.Artists) &&
                left.AlbumTitle == right.AlbumTitle && left.TrackTitle == right.TrackTitle &&
                AreDatesEquivalent(left.StartedAt, right.StartedAt) && AreDatesEquivalent(left.EndsAt, right.EndsAt) &&
                left.Duration == right.Duration && left.TrackId == right.TrackId && left.SessionId == right.SessionId &&
                left.AlbumArtUrl == right.AlbumArtUrl && left.TrackUrl == right.TrackUrl;

        private static bool AreRichGamesEquivalent(RichGame left, RichGame right)
            => left.State == right.State && left.ApplicationId == right.ApplicationId &&
                AreAssetsEquivalent(left.SmallAsset, right.SmallAsset) && AreAssetsEquivalent(left.LargeAsset, right.LargeAsset) &&
                ArePartiesEquivalent(left.Party, right.Party) && AreSecretsEquivalent(left.Secrets, right.Secrets) &&
                AreTimestampsEquivalent(left.Timestamps, right.Timestamps);

        private static bool AreAssetsEquivalent(GameAsset left, GameAsset right)
            => ReferenceEquals(left, right) || (left is not null && right is not null &&
                left.ApplicationId == right.ApplicationId && left.ImageId == right.ImageId && left.Text == right.Text);

        private static bool ArePartiesEquivalent(GameParty left, GameParty right)
            => ReferenceEquals(left, right) || (left is not null && right is not null &&
                left.Id == right.Id && left.Members == right.Members && left.Capacity == right.Capacity);

        private static bool AreSecretsEquivalent(GameSecrets left, GameSecrets right)
            => ReferenceEquals(left, right) || (left is not null && right is not null &&
                left.Match == right.Match && left.Join == right.Join && left.Spectate == right.Spectate);

        private static bool AreTimestampsEquivalent(GameTimestamps left, GameTimestamps right)
            => ReferenceEquals(left, right) || (left is not null && right is not null &&
                AreDatesEquivalent(left.Start, right.Start) && AreDatesEquivalent(left.End, right.End));

        private static bool AreDatesEquivalent(DateTimeOffset? left, DateTimeOffset? right)
            => left.HasValue ? right.HasValue && left.Value.EqualsExact(right.Value) : !right.HasValue;

        private static bool AreEmotesEquivalent(IEmote left, IEmote right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null || left.GetType() != right.GetType())
                return false;

            return (left, right) switch
            {
                (GuildEmote a, GuildEmote b) when left.GetType() == typeof(GuildEmote) =>
                    a.Id == b.Id && a.Name == b.Name && a.Animated == b.Animated && a.IsManaged == b.IsManaged &&
                    a.RequireColons == b.RequireColons && a.CreatorId == b.CreatorId && a.IsAvailable == b.IsAvailable &&
                    AreSequencesEquivalent(a.RoleIds, b.RoleIds),
                (Emoji a, Emoji b) when left.GetType() == typeof(Emoji) => a.Name == b.Name,
                _ => false
            };
        }

        private static bool AreSequencesEquivalent<T>(IEnumerable<T> left, IEnumerable<T> right)
            => ReferenceEquals(left, right) || (left is not null && right is not null && left.SequenceEqual(right));
    }
}
