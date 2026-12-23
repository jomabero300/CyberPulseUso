using CyberPulseUso.Mobile.Services.Interfaces;
using CyberPulseUso.Mobile.ViewModels.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;

namespace CyberPulseUso.Mobile.Views;

public partial class HomePage : ContentPage, INotifyPropertyChanged
{
    private readonly ITokenService _tokenService;
    public FacebookNewsViewModel NewsViewModel { get; }

    private bool _canManageNews;
    public bool CanManageNews
    {
        get => _canManageNews;
        set { _canManageNews = value; OnPropertyChanged(); }
    }


    private IDispatcherTimer? _carouselTimer;
    private static readonly TimeSpan _autoSlideInterval = TimeSpan.FromSeconds(5);

    public HomePage(ITokenService tokenService, FacebookNewsViewModel newsViewModel)
    {
        _tokenService = tokenService;
        NewsViewModel = newsViewModel;
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshPermissionsAsync();
        await NewsViewModel.LoadAsync();
        StartAutoSlide();
    }
    protected override void OnDisappearing()
    {
        StopAutoSlide();
        base.OnDisappearing();
    }
    private void StartAutoSlide()
    {
        if (_carouselTimer is null)
        {
            _carouselTimer = Dispatcher.CreateTimer();
            _carouselTimer.Interval = _autoSlideInterval;
            _carouselTimer.Tick += (_, _) =>
            {
                if (NewsViewModel.News.Count <= 1 || NewsViewModel.IsBusy)
                    return;

                NewsViewModel.MoveNext();
            };
        }

        if (!_carouselTimer.IsRunning)
            _carouselTimer.Start();
    }

    private void StopAutoSlide()
    {
        if (_carouselTimer?.IsRunning == true)
            _carouselTimer.Stop();
    }

    private void RestartAutoSlide()
    {
        StopAutoSlide();
        StartAutoSlide();
    }


    private async Task RefreshPermissionsAsync()
    {
        var user = await _tokenService.GetUserSessionAsync();
        var role = user?.UserType?.Trim();

        var isAdmin =
            string.Equals(role, "SAdm", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role, "Admi", StringComparison.OrdinalIgnoreCase);

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            CanManageNews = isAdmin;
            PublishNewsButton.IsVisible = isAdmin;
        });
    }

    private async void OnAddFacebookNewsClicked(object? sender, EventArgs e)
    {
        if (!CanManageNews)
        {
            await DisplayAlertAsync("Permisos", "Solo Admi y SAdm pueden publicar noticias.", "OK");
            return;
        }

        var url = await DisplayPromptAsync(
            "Nueva noticia de Facebook",
            "Pega el enlace compartido desde Facebook:",
            "Siguiente",
            "Cancelar",
            placeholder: "https://www.facebook.com/...",
            keyboard: Keyboard.Url);

        if (string.IsNullOrWhiteSpace(url)) return;

        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme is not ("https" or "http")) ||
            (!uri.Host.Contains("facebook.com", StringComparison.OrdinalIgnoreCase) &&
             !uri.Host.Equals("fb.watch", StringComparison.OrdinalIgnoreCase) &&
             !uri.Host.Equals("m.facebook.com", StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlertAsync("Enlace inválido", "Debe ser un enlace válido de Facebook.", "OK");
            return;
        }

        var title = await DisplayPromptAsync(
            "Título (opcional)",
            "Escribe un encabezado corto para el carrusel:",
            "Publicar",
            "Omitir",
            placeholder: "Ej. Comunicado oficial");

        var ok = await NewsViewModel.CreateAsync(url, title);
        if (!ok)
        {
            var msg = string.IsNullOrWhiteSpace(NewsViewModel.ErrorMessage)
                ? "No se pudo publicar el enlace en el servidor."
                : NewsViewModel.ErrorMessage;

            await DisplayAlertAsync("Error", msg, "OK");
            return;
        }

        await DisplayAlertAsync("Publicado", "La noticia se guardó correctamente.", "OK");
    }

    private void OnPreviousNewsClicked(object? sender, EventArgs e) => NewsViewModel.MovePrevious();
    private void OnNextNewsClicked(object? sender, EventArgs e) => NewsViewModel.MoveNext();

    private async void OnOpenFacebookClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: string url } && Uri.TryCreate(url, UriKind.Absolute, out var uri))
            await Launcher.Default.OpenAsync(uri);
    }

    public new event PropertyChangedEventHandler? PropertyChanged;
    protected new void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}