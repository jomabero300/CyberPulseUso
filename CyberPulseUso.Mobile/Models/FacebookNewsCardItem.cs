using CyberPulseUso.Shared.Entities.Lnpa;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CyberPulseUso.Mobile.Models;

public sealed class FacebookNewsCardItem : INotifyPropertyChanged
{
    private string? _previewImageUrl;
    private string? _previewDescription;

    public FacebookNewsCardItem(FacebookNewsItem source)
    {
        Id = source.Id;
        FacebookUrl = source.FacebookUrl;
        Title = source.Title;
    }

    public int Id { get; }
    public string FacebookUrl { get; }
    public string? Title { get; }

    public string DisplayTitle =>
        string.IsNullOrWhiteSpace(Title) ? "Noticia en Facebook" : Title.Trim();

    public string DomainLabel =>
        Uri.TryCreate(FacebookUrl, UriKind.Absolute, out var uri)
            ? uri.Host.Replace("www.", "", StringComparison.OrdinalIgnoreCase)
            : "facebook.com";

    public string? PreviewImageUrl
    {
        get => _previewImageUrl;
        set
        {
            if (_previewImageUrl == value) return;
            _previewImageUrl = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasPreviewImage));
        }
    }

    public string? PreviewDescription
    {
        get => _previewDescription;
        set
        {
            if (_previewDescription == value) return;
            _previewDescription = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(DisplayDescription));
        }
    }

    public bool HasPreviewImage => !string.IsNullOrWhiteSpace(PreviewImageUrl);

    public string DisplayDescription =>
        !string.IsNullOrWhiteSpace(PreviewDescription)
            ? PreviewDescription!
            : "Publicación compartida. Toca el botón para ver fotos, texto y comentarios en Facebook.";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}