using CyberPulseUso.Mobile.Models;
using CyberPulseUso.Mobile.Services.Interfaces;
using CyberPulseUso.Mobile.ViewModels.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;

namespace CyberPulseUso.Mobile.Views.Lnpa.DirectPayrollSettlementNs;

public partial class DirectPayrollSettlementListPage : ContentPage
{
    private readonly DirectPayrollSettlementViewModel _viewModel;
    private readonly ITokenService _tokenService;
    private UserSession? _userSession;
    public DirectPayrollSettlementListPage(DirectPayrollSettlementViewModel viewModel, ITokenService tokenService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _tokenService = tokenService;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _userSession = await _tokenService.GetUserSessionAsync();

        _viewModel.IsAdministrator =
            _userSession?.UserType == "Admi" ||
            _userSession?.UserType == "SAdm";

        // En el controlador DirectPayrollSettlementsController el rol operativo es "Dire"
        _viewModel.IsWorker = _userSession?.UserType == "Dire";

        await _viewModel.LoadAsync();

        if (!string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
        {
            await DisplayAlertAsync(
                "Error",
                _viewModel.ErrorMessage,
                "Aceptar");
        }
    }
    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        await _viewModel.SearchAsync();
    }

    private async void OnPreviousPageClicked(object? sender, EventArgs e)
    {
        await _viewModel.PreviousPageAsync();
    }

    private async void OnNextPageClicked(object? sender, EventArgs e)
    {
        await _viewModel.NextPageAsync();
    }
    private async void OnPdfClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy ||
            sender is not ImageButton button ||
            button.CommandParameter is not DirectPayrollSettlement settlement)
            return;

        if (string.IsNullOrWhiteSpace(settlement.UserId))
        {
            await DisplayAlertAsync(
                "PDF",
                "No se encontró el identificador del trabajador.",
                "Aceptar");
            return;
        }

        var fileBytes = await _viewModel.GeneratePdfAsync(
            settlement.Date,
            settlement.ChargeId,
            settlement.UserId);

        if (fileBytes == null)
        {
            if (!string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            {
                await DisplayAlertAsync(
                    "Error",
                    _viewModel.ErrorMessage,
                    "Aceptar");
            }

            return;
        }

        await SaveAndOpenFileAsync(
            fileBytes,
            $"LiquidacionDirecta_{settlement.Date:yyyyMMdd_HHmm}.pdf",
            "application/pdf");
    }

    private async Task SaveAndOpenFileAsync(byte[] fileBytes, string fileName, string contentType)
    {
        try
        {
            var filePath = Path.Combine(
                FileSystem.CacheDirectory,
                fileName);

            await File.WriteAllBytesAsync(filePath, fileBytes);

            await Launcher.Default.OpenAsync(
                new OpenFileRequest
                {
                    File = new ReadOnlyFile(filePath, contentType)
                });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Archivo",
                $"No fue posible abrir el archivo: {ex.Message}",
                "Aceptar");
        }
    }
    private void OnTotalToPayBindingContextChanged(object? sender, EventArgs e)
    {
        if (sender is Label label &&
            label.BindingContext is DirectPayrollSettlement settlement)
        {
            label.Text = (settlement.AccruedValue - settlement.DeductedValue)
                .ToString("N2");
        }
    }
    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy ||
            sender is not ImageButton button ||
            button.CommandParameter is not DirectPayrollSettlement settlement)
            return;

        try
        {
            _viewModel.IsBusy = true;

            var settlements = await _viewModel.GetForEditAsync(
                settlement.Date,
                settlement.ChargeId,
                settlement.UserId!);

            if (settlements == null || settlements.Count == 0)
            {
                await DisplayAlertAsync(
                    "Editar liquidación directa",
                    !string.IsNullOrWhiteSpace(_viewModel.ErrorMessage)
                        ? _viewModel.ErrorMessage
                        : "No se encontraron conceptos para esta liquidación.",
                    "Aceptar");

                return;
            }

            var editPage = new DirectPayrollSettlementEditPage(
                settlement,
                settlements,
                _viewModel);

            await Navigation.PushAsync(editPage);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }

    private async void OnCreateClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
            return;

        try
        {
            _viewModel.IsBusy = true;

            var settlements = await _viewModel.GetForCreateAsync();

            if (settlements == null || settlements.Count == 0)
            {
                await DisplayAlertAsync(
                    "Crear liquidación directa",
                    !string.IsNullOrWhiteSpace(_viewModel.ErrorMessage)
                        ? _viewModel.ErrorMessage
                        : "No se encontraron conceptos para crear la liquidación.",
                    "Aceptar");

                return;
            }

            var createPage = new DirectPayrollSettlementCreatePage(
                settlements,
                _viewModel,
                _tokenService);

            await Navigation.PushAsync(createPage);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
        finally
        {
            _viewModel.IsBusy = false;
        }
    }
}