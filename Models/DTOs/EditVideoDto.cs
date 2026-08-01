using System.ComponentModel.DataAnnotations;

namespace PlaylistApp.Models.DTOs
{
    public class EditVideoDto
    {
        public string PlaylistId { get; set; } = string.Empty;
        public int Index { get; set; }

        [Required(ErrorMessage = "Track Name is required.")]
        public string TrackName { get; set; } = string.Empty;

        [Required(ErrorMessage = "YouTube URL is required.")]
        public string YouTubeUrl { get; set; } = string.Empty;
    }
}
