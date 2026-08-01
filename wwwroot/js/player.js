function playTrack(row) {
  document.querySelectorAll('.track-row').forEach(function (r) {
    r.classList.remove('is-playing');
  });

  var videoId = row.getAttribute('data-video-id');
  if (!videoId) {
    return;
  }

  var title = row.getAttribute('data-title') || 'Untitled Track';
  var empty = document.getElementById('now-playing-empty');
  var content = document.getElementById('now-playing-content');
  var video = document.getElementById('now-playing-video');
  var titleEl = document.getElementById('now-playing-track-title');

  row.classList.add('is-playing');
  titleEl.textContent = title;
  video.innerHTML = '<iframe src="https://www.youtube.com/embed/' + videoId + '?autoplay=1" allow="autoplay; encrypted-media" allowfullscreen></iframe>';

  empty.style.display = 'none';
  content.style.display = 'flex';
}

document.addEventListener('submit', function (event) {
  var form = event.target;
  if (!form.classList || !form.classList.contains('confirm-delete-form')) {
    return;
  }

  var message = form.getAttribute('data-confirm-message') || 'Are you sure?';
  var confirmed = confirm(message);
  if (!confirmed) {
    event.preventDefault();
  }
});
