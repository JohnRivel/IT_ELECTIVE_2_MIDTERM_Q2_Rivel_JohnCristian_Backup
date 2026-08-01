using System.Text.RegularExpressions;

namespace PlaylistApp.Helpers
{
    public static class YouTubeHelper
    {
        public static string? GetVideoId(string youTubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youTubeUrl))
            {
                return null;
            }

            var shortMatch = Regex.Match(youTubeUrl, @"youtu\.be/([a-zA-Z0-9_-]{6,})");
            if (shortMatch.Success)
            {
                return shortMatch.Groups[1].Value;
            }

            var watchMatch = Regex.Match(youTubeUrl, @"[?&]v=([a-zA-Z0-9_-]{6,})");
            if (watchMatch.Success)
            {
                return watchMatch.Groups[1].Value;
            }

            var embedMatch = Regex.Match(youTubeUrl, @"embed/([a-zA-Z0-9_-]{6,})");
            if (embedMatch.Success)
            {
                return embedMatch.Groups[1].Value;
            }

            return null;
        }

        public static string? GetEmbedUrl(string youTubeUrl)
        {
            var videoId = GetVideoId(youTubeUrl);
            return videoId == null ? null : $"https://www.youtube.com/embed/{videoId}?autoplay=1";
        }

        public static string? GetThumbnailUrl(string youTubeUrl)
        {
            var videoId = GetVideoId(youTubeUrl);
            return videoId == null ? null : $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
        }
    }
}
