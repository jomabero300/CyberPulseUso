using CyberPulseUso.Mobile.Models;
using CyberPulseUso.Mobile.Services.Interfaces;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;

namespace CyberPulseUso.Mobile.ViewModels.Lnpa;

public class FacebookNewsViewModel : INotifyPropertyChanged
{
    private readonly IApiRepository _apiRepository;
    private const string _baseUrl = "api/facebookNewsitems";
    private const int _maxItems = 5;

    private static readonly HttpClient _previewClient = new(new HttpClientHandler
    {
        AllowAutoRedirect = true
    })
    {
        Timeout = TimeSpan.FromSeconds(5)
    };

    private static readonly Dictionary<string, (string? Image, string? Description)> _previewCache = [];

    private bool _isBusy;
    private int _currentIndex;
    private string _errorMessage = string.Empty;

    public ObservableCollection<FacebookNewsCardItem> News { get; } = [];

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return;
            _isBusy = value;
            OnPropertyChanged();
        }
    }

    public int CurrentIndex
    {
        get => _currentIndex;
        set
        {
            if (_currentIndex == value) return;
            _currentIndex = value;
            OnPropertyChanged();
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage == value) return;
            _errorMessage = value;
            OnPropertyChanged();
        }
    }

    public FacebookNewsViewModel(IApiRepository apiRepository)
    {
        _apiRepository = apiRepository;
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            cancellationToken.ThrowIfCancellationRequested();
            var items = await _apiRepository.GetAsync<List<FacebookNewsItem>>(_baseUrl);
            cancellationToken.ThrowIfCancellationRequested();

            var ordered = (items ?? [])
                .OrderByDescending(x => x.Id)
                .Take(_maxItems)
                .Select(x => new FacebookNewsCardItem(x))
                .ToList();

            var currentIds = News.Select(x => x.Id).ToList();
            var incomingIds = ordered.Select(x => x.Id).ToList();

            if (!currentIds.SequenceEqual(incomingIds))
            {
                News.Clear();
                foreach (var item in ordered)
                    News.Add(item);

                CurrentIndex = 0;
            }

            if (News.Count > 0)
                _ = EnrichPreviewsAsync(News.ToList());
        }
        catch (Exception ex)
        {
            ErrorMessage = GetErrorMessage(ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<bool> CreateAsync(string facebookUrl, string? title)
    {
        if (string.IsNullOrWhiteSpace(facebookUrl) || IsBusy)
            return false;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            var dto = new FacebookNewsItemDTO
            {
                FacebookUrl = facebookUrl.Trim(),
                Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim()
            };

            await _apiRepository.PostAsync<FacebookNewsItemDTO, object>($"{_baseUrl}/full", dto);

            IsBusy = false;
            await LoadAsync();
            return true;
        }
        catch (Exception ex)
        {
            ErrorMessage = GetErrorMessage(ex);
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static async Task EnrichPreviewsAsync(IEnumerable<FacebookNewsCardItem> items)
    {
        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.FacebookUrl))
                continue;

            if (_previewCache.TryGetValue(item.FacebookUrl, out var cached))
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    item.PreviewImageUrl = cached.Image;
                    item.PreviewDescription = cached.Description;
                });
                continue;
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, item.FacebookUrl);
                request.Headers.TryAddWithoutValidation("User-Agent", "facebookexternalhit/1.1");

                using var response = await _previewClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                    continue;

                var html = await response.Content.ReadAsStringAsync();
                var image = ExtractMetaContent(html, "og:image");
                var description = ExtractMetaContent(html, "og:description");

                _previewCache[item.FacebookUrl] = (image, description);

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    item.PreviewImageUrl = image;
                    item.PreviewDescription = description;
                });
            }
            catch
            {
                // Si Facebook bloquea o agota tiempo, se conserva el respaldo limpio
            }
        }
    }

    private static string? ExtractMetaContent(string html, string property)
    {
        var marker = $"property=\"{property}\"";
        var idx = html.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idx < 0) return null;

        var contentIdx = html.IndexOf("content=\"", idx, StringComparison.OrdinalIgnoreCase);
        if (contentIdx < 0) return null;

        contentIdx += "content=\"".Length;
        var endIdx = html.IndexOf('"', contentIdx);
        if (endIdx <= contentIdx) return null;

        return WebUtility.HtmlDecode(html[contentIdx..endIdx]).Trim();
    }

    public void MovePrevious()
    {
        if (News.Count == 0) return;
        CurrentIndex = CurrentIndex > 0 ? CurrentIndex - 1 : News.Count - 1;
    }

    public void MoveNext()
    {
        if (News.Count == 0) return;
        CurrentIndex = (CurrentIndex + 1) % News.Count;
    }

    private static string GetErrorMessage(Exception ex)
    {
        if (ex.Message.Contains("ERR002", StringComparison.OrdinalIgnoreCase))
            return Literals.ERR002;

        if (ex.Message.Contains("ERR003", StringComparison.OrdinalIgnoreCase))
            return Literals.ERR003;

        return ex.Message;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
