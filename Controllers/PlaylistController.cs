using Microsoft.AspNetCore.Mvc;
using PlaylistApp.Filters;
using PlaylistApp.Models.DTOs;
using PlaylistApp.Models.Entities;
using PlaylistApp.Data;

namespace PlaylistApp.Controllers
{
    [AuthorizeSession]
    public class PlaylistController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.Username = HttpContext.Session.GetString("UserSession");
            return View(MockDatabase.Playlists);
        }

        [HttpGet]
        public IActionResult Details(string id)
        {
            var playlist = MockDatabase.Playlists.FirstOrDefault(p => p.Id == id);
            if (playlist == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Username = HttpContext.Session.GetString("UserSession");
            return View(playlist);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var dto = new CreatePlaylistDto();
            dto.Videos.Add(new CreateVideoDto());
            return View(dto);
        }

        [HttpPost]
        public IActionResult AddVideoRow(CreatePlaylistDto dto)
        {
            dto.Videos.Add(new CreateVideoDto());
            ModelState.Clear();
            return View("Create", dto);
        }

        [HttpPost]
        public IActionResult RemoveVideoRow(CreatePlaylistDto dto, int index)
        {
            if (index >= 0 && index < dto.Videos.Count)
            {
                dto.Videos.RemoveAt(index);
            }
            ModelState.Clear();
            return View("Create", dto);
        }

        [HttpPost]
        public IActionResult Save(CreatePlaylistDto dto)
        {
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(dto.Title))
            {
                ModelState.AddModelError(nameof(dto.Title), "Playlist Title is required.");
            }

            var hasCompleteTrack = false;

            for (int i = 0; i < dto.Videos.Count; i++)
            {
                var video = dto.Videos[i];
                var hasUrl = !string.IsNullOrWhiteSpace(video.YouTubeUrl);
                var hasName = !string.IsNullOrWhiteSpace(video.TrackName);

                if (!hasUrl && !hasName)
                {
                    continue;
                }

                if (!hasUrl)
                {
                    ModelState.AddModelError($"Videos[{i}].YouTubeUrl", "YouTube URL is required.");
                }

                if (!hasName)
                {
                    ModelState.AddModelError($"Videos[{i}].TrackName", "Track Name is required.");
                }

                if (hasUrl && hasName)
                {
                    hasCompleteTrack = true;
                }
            }

            if (!hasCompleteTrack)
            {
                ModelState.AddModelError("", "Add at least one track with a Track Name and YouTube URL.");
            }

            if (!ModelState.IsValid)
            {
                return View("Create", dto);
            }

            var playlist = new Playlist
            {
                Title = dto.Title,
                CreatorName = HttpContext.Session.GetString("UserSession") ?? "Akane"
            };

            foreach (var v in dto.Videos)
            {
                if (!string.IsNullOrWhiteSpace(v.YouTubeUrl) && !string.IsNullOrWhiteSpace(v.TrackName))
                {
                    playlist.Videos.Add(new VideoItem { YouTubeUrl = v.YouTubeUrl, TrackName = v.TrackName });
                }
            }

            MockDatabase.Playlists.Add(playlist);
            return RedirectToAction("Details", new { id = playlist.Id });
        }

        [HttpGet]
        public IActionResult EditVideo(string playlistId, int index)
        {
            var playlist = MockDatabase.Playlists.FirstOrDefault(p => p.Id == playlistId);
            if (playlist == null || index < 0 || index >= playlist.Videos.Count)
            {
                return RedirectToAction("Index");
            }

            var video = playlist.Videos[index];
            var dto = new EditVideoDto
            {
                PlaylistId = playlistId,
                Index = index,
                TrackName = video.TrackName,
                YouTubeUrl = video.YouTubeUrl
            };

            ViewBag.PlaylistTitle = playlist.Title;
            return View(dto);
        }

        [HttpPost]
        public IActionResult EditVideo(EditVideoDto dto)
        {
            var playlist = MockDatabase.Playlists.FirstOrDefault(p => p.Id == dto.PlaylistId);
            if (playlist == null || dto.Index < 0 || dto.Index >= playlist.Videos.Count)
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.PlaylistTitle = playlist.Title;
                return View(dto);
            }

            playlist.Videos[dto.Index].TrackName = dto.TrackName;
            playlist.Videos[dto.Index].YouTubeUrl = dto.YouTubeUrl;

            return RedirectToAction("Details", new { id = dto.PlaylistId });
        }

        [HttpPost]
        public IActionResult DeleteVideo(string playlistId, int index)
        {
            var playlist = MockDatabase.Playlists.FirstOrDefault(p => p.Id == playlistId);
            if (playlist != null && index >= 0 && index < playlist.Videos.Count)
            {
                playlist.Videos.RemoveAt(index);
            }

            return RedirectToAction("Details", new { id = playlistId });
        }

        [HttpPost]
        public IActionResult DeletePlaylist(string id)
        {
            var playlist = MockDatabase.Playlists.FirstOrDefault(p => p.Id == id);
            if (playlist != null)
            {
                MockDatabase.Playlists.Remove(playlist);
            }

            return RedirectToAction("Index");
        }
    }
}
