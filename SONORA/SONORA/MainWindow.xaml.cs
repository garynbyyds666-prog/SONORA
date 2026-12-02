using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Windows.Media.Control;
using Windows.Storage.Streams;
using System.Runtime.InteropServices;

namespace SONORA;

public partial class MainWindow : Window
{
    private GlobalSystemMediaTransportControlsSessionManager? _manager;
    private GlobalSystemMediaTransportControlsSession? _session;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromMilliseconds(450) };
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(8) };
    private List<LyricLine> _lyrics = [];
    private string _trackKey = "";
    private bool _dragging;
    private bool _updatingSlider;
    private bool _isPlaying;
    private TimeSpan _duration;

    public MainWindow()
    {
        InitializeComponent();
        _timer.Tick += Timer_Tick;
        SourceText.Text = "WINDOWS MEDIA CONTROL";
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        EnableBackdrop();
        try
        {
            _manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            _manager.CurrentSessionChanged += Manager_CurrentSessionChanged;
            _manager.SessionsChanged += Manager_SessionsChanged;
            await RefreshSessionAsync();
            _timer.Start();
        }
        catch (Exception ex)
        {
            StatusText.Text = "  ·  MEDIA ACCESS UNAVAILABLE";
            CurrentLyric.Text = "Could not access Windows media sessions.";
            NextLyric.Text = ex.Message;
        }
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _timer.Stop();
        _http.Dispose();
    }

    private async void Manager_CurrentSessionChanged(GlobalSystemMediaTransportControlsSessionManager sender, CurrentSessionChangedEventArgs args)
        => await Dispatcher.InvokeAsync(async () => await RefreshSessionAsync());

    private async void Manager_SessionsChanged(GlobalSystemMediaTransportControlsSessionManager sender, SessionsChangedEventArgs args)
        => await Dispatcher.InvokeAsync(async () => await RefreshSessionAsync());

    private async Task RefreshSessionAsync()
    {
        if (_manager is null) return;
        var next = _manager.GetCurrentSession();
        if (!ReferenceEquals(next, _session))
        {
            if (_session is not null) _session.MediaPropertiesChanged -= Session_MediaPropertiesChanged;
            _session = next;
            if (_session is not null) _session.MediaPropertiesChanged += Session_MediaPropertiesChanged;
        }
        if (_session is null)
        {
            StatusText.Text = "  ·  WAITING FOR MEDIA";
            TrackTitle.Text = "Nothing playing";
            ArtistText.Text = "Start music in Spotify, browser, or another media app";
            AlbumText.Text = "SONORA · WINDOWS MEDIA SESSION";
            CurrentLyric.Text = "Lyrics will appear when a track is detected.";
            NextLyric.Text = "";
            AlbumArt.Source = null;
            ArtPlaceholder.Visibility = Visibility.Visible;
            _lyrics.Clear();
            _trackKey = "";
            return;
        }

        try
        {
            var props = await _session.TryGetMediaPropertiesAsync();
            var title = props.Title ?? "Unknown title";
            var artist = props.Artist ?? "Unknown artist";
            TrackTitle.Text = title;
            ArtistText.Text = artist;
            AlbumText.Text = string.IsNullOrWhiteSpace(props.AlbumTitle) ? " " : props.AlbumTitle;
            StatusText.Text = "  ·  CONNECTED";
            SourceText.Text = _session.SourceAppUserModelId?.Split('!').LastOrDefault() ?? "MEDIA SESSION";
            var key = $"{title}|{artist}|{props.AlbumTitle}";
            if (key != _trackKey)
            {
                _trackKey = key;
                _lyrics.Clear();
                CurrentLyric.Text = "Finding lyrics…";
                NextLyric.Text = "";
                await LoadLyricsAsync(title, artist, props.AlbumTitle ?? "");
            }
            await LoadArtworkAsync(props);
            UpdatePlaybackState();
        }
        catch
        {
            StatusText.Text = "  ·  CONNECTED";
        }
    }

    private async void Session_MediaPropertiesChanged(GlobalSystemMediaTransportControlsSession sender, MediaPropertiesChangedEventArgs args)
        => await Dispatcher.InvokeAsync(async () => await RefreshSessionAsync());

    private async Task LoadArtworkAsync(GlobalSystemMediaTransportControlsSessionMediaProperties props)
    {
        try
        {
            if (props.Thumbnail is null) return;
            IRandomAccessStreamWithContentType stream = await props.Thumbnail.OpenReadAsync();
            using var reader = new DataReader(stream.GetInputStreamAt(0));
            await reader.LoadAsync((uint)stream.Size);
            var bytes = new byte[(int)stream.Size];
            reader.ReadBytes(bytes);
            var bitmap = new BitmapImage();
            using var memory = new MemoryStream(bytes);
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = memory;
            bitmap.EndInit();
            bitmap.Freeze();
            AlbumArt.Source = bitmap;
            ArtPlaceholder.Visibility = Visibility.Collapsed;
        }
        catch
        {
            AlbumArt.Source = null;
            ArtPlaceholder.Visibility = Visibility.Visible;
        }
    }

    private async Task LoadLyricsAsync(string title, string artist, string album)
    {
        try
        {
            var url = "https://lrclib.net/api/get?track_name=" + Uri.EscapeDataString(title)
                + "&artist_name=" + Uri.EscapeDataString(artist)
                + "&album_name=" + Uri.EscapeDataString(album);
            using var response = await _http.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<LrcLibTrack>(json);
                if (!string.IsNullOrWhiteSpace(result?.SyncedLyrics))
                {
                    _lyrics = ParseLrc(result.SyncedLyrics);
                }
                else if (!string.IsNullOrWhiteSpace(result?.PlainLyrics))
                {
                    CurrentLyric.Text = result.PlainLyrics;
                    NextLyric.Text = "Plain lyrics · no timestamp data";
                    LyricsStatus.Text = "  ·  PLAIN LYRICS";
                    return;
                }
            }

            if (_lyrics.Count == 0)
            {
                var searchUrl = "https://lrclib.net/api/search?track_name=" + Uri.EscapeDataString(title)
                    + "&artist_name=" + Uri.EscapeDataString(artist);
                var searchJson = await _http.GetStringAsync(searchUrl);
                var results = JsonSerializer.Deserialize<List<LrcLibTrack>>(searchJson) ?? [];
                var match = results.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.SyncedLyrics));
                if (match?.SyncedLyrics is not null) _lyrics = ParseLrc(match.SyncedLyrics);
            }

            if (_lyrics.Count == 0)
            {
                CurrentLyric.Text = "No synced lyrics found.";
                NextLyric.Text = "Try another track or check LRCLIB availability.";
                LyricsStatus.Text = "  ·  LYRICS NOT FOUND";
            }
            else
            {
                LyricsStatus.Text = "  ·  SYNCED LYRICS";
                UpdateLyrics(GetPosition());
            }
        }
        catch
        {
            CurrentLyric.Text = "Lyrics service unavailable.";
            NextLyric.Text = "Check your internet connection.";
            LyricsStatus.Text = "  ·  LYRICS OFFLINE";
        }
    }

    private static List<LyricLine> ParseLrc(string text)
    {
        var lines = new List<LyricLine>();
        foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var matches = System.Text.RegularExpressions.Regex.Matches(line, @"\[(\d{1,2}):(\d{2})(?:\.(\d{1,3}))?\]");
            var lyric = System.Text.RegularExpressions.Regex.Replace(line, @"\[\d{1,2}:\d{2}(?:\.\d{1,3})?\]", "").Trim();
            foreach (System.Text.RegularExpressions.Match m in matches)
            {
                var minutes = int.Parse(m.Groups[1].Value);
                var seconds = int.Parse(m.Groups[2].Value);
                var fraction = m.Groups[3].Success ? m.Groups[3].Value.PadRight(3, '0')[..3] : "000";
                var milliseconds = int.Parse(fraction);
                lines.Add(new LyricLine(TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds) + TimeSpan.FromMilliseconds(milliseconds), lyric));
            }
        }
        return lines.OrderBy(x => x.Time).ToList();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdatePlaybackState();
        UpdateLyrics(GetPosition());
    }

    private TimeSpan GetPosition()
    {
        try { return _session?.GetTimelineProperties().Position ?? TimeSpan.Zero; }
        catch { return TimeSpan.Zero; }
    }

    private void UpdatePlaybackState()
    {
        if (_session is null) return;
        try
        {
            var info = _session.GetPlaybackInfo();
            _isPlaying = info.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
            PlayPauseButton.Content = _isPlaying ? "Ⅱ" : "▶";
            var timeline = _session.GetTimelineProperties();
            _duration = timeline.EndTime - timeline.StartTime;
            if (_duration < TimeSpan.Zero) _duration = TimeSpan.Zero;
            if (!_dragging && !_updatingSlider && _duration.TotalSeconds > 0)
            {
                _updatingSlider = true;
                ProgressSlider.Value = Math.Clamp(GetPosition().TotalSeconds / _duration.TotalSeconds * 100, 0, 100);
                _updatingSlider = false;
            }
            ElapsedText.Text = FormatTime(GetPosition());
            DurationText.Text = FormatTime(_duration);
        }
        catch { }
    }

    private void UpdateLyrics(TimeSpan position)
    {
        if (_lyrics.Count == 0) return;
        var index = _lyrics.FindLastIndex(x => x.Time <= position);
        if (index < 0)
        {
            CurrentLyric.Text = "♪";
            NextLyric.Text = _lyrics[0].Text;
            return;
        }
        CurrentLyric.Text = string.IsNullOrWhiteSpace(_lyrics[index].Text) ? "♪" : _lyrics[index].Text;
        NextLyric.Text = index + 1 < _lyrics.Count ? _lyrics[index + 1].Text : "";
    }

    private static string FormatTime(TimeSpan time) => $"{(int)time.TotalMinutes}:{time.Seconds:00}";

    private async void PlayPause_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        try
        {
            if (_isPlaying) await _session.TryPauseAsync();
            else await _session.TryPlayAsync();
            UpdatePlaybackState();
        }
        catch { }
    }

    private async void Previous_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not null) try { await _session.TrySkipPreviousAsync(); } catch { }
    }

    private async void Next_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not null) try { await _session.TrySkipNextAsync(); } catch { }
    }

    private void ProgressSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) => _dragging = true;

    private async void ProgressSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        _dragging = false;
        if (_session is null || _duration <= TimeSpan.Zero) return;
        var target = TimeSpan.FromSeconds(_duration.TotalSeconds * ProgressSlider.Value / 100);
        try { await _session.TryChangePlaybackPositionAsync(target.Ticks); } catch { }
    }

    private void ProgressSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_dragging && _duration > TimeSpan.Zero)
            ElapsedText.Text = FormatTime(TimeSpan.FromSeconds(_duration.TotalSeconds * ProgressSlider.Value / 100));
    }

    private void Pin_Click(object sender, RoutedEventArgs e) => Topmost = PinButton.IsChecked == true;
    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed) DragMove();
    }

    private void EnableBackdrop()
    {
        try
        {
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            int backdrop = 3; // DWMSBT_TRANSIENTWINDOW (acrylic-like system backdrop)
            DwmSetWindowAttribute(hwnd, 38, ref backdrop, sizeof(int));
            int corners = 2; // DWMWCP_ROUND
            DwmSetWindowAttribute(hwnd, 33, ref corners, sizeof(int));
        }
        catch { }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int valueSize);

    private sealed record LyricLine(TimeSpan Time, string Text);

    private sealed class LrcLibTrack
    {
        [JsonPropertyName("syncedLyrics")] public string? SyncedLyrics { get; set; }
        [JsonPropertyName("plainLyrics")] public string? PlainLyrics { get; set; }
    }
}
