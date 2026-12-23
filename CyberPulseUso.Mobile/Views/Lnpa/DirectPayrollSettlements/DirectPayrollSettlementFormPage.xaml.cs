using CyberPulseUso.Mobile.ViewModels.Lnpa;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using System.Globalization;

namespace CyberPulseUso.Mobile.Views.Lnpa.DirectPayrollSettlements;

public partial class DirectPayrollSettlementFormPage : ContentPage
{
    private readonly DirectPayrollSettlementsViewModel _viewModel;
    private readonly DirectPayrollSettlement? _settlement;
    private List<DirectPayrollSettlementDTO> _items = [];

    private bool _initialized;
    public DirectPayrollSettlementFormPage(DirectPayrollSettlementsViewModel viewModel, DirectPayrollSettlement? settlement)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _settlement = settlement;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_initialized)
            return;

        _initialized = true;

        await LoadFormAsync();
    }

    private async Task LoadFormAsync()
    {
        try
        {
            LblError.IsVisible = false;
            LayoutSaving.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            if (_settlement != null && !string.IsNullOrWhiteSpace(_settlement.UserId))
            {
                LblTitle.Text = "Editar liquidación directa";
                Title = "Editar liquidación directa";

                _items = await _viewModel.GetSettlementForEditAsync(
                    _settlement.Date,
                    _settlement.ChargeId,
                    _settlement.UserId);
            }
            else
            {
                LblTitle.Text = "Nueva liquidación directa";
                Title = "Nueva liquidación directa";

                _items = await _viewModel.GetSettlementTemplateAsync();
            }

            CvConcepts.ItemsSource = _items;
            RecalculateTotals();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
        finally
        {
            LayoutSaving.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private void OnAmountTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry || entry.BindingContext is not DirectPayrollSettlementDTO item)
            return;

        if (int.TryParse(e.NewTextValue, NumberStyles.Integer, CultureInfo.CurrentCulture, out var amount) ||
            int.TryParse(e.NewTextValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out amount))
        {
            if (amount < 0)
                amount = 0;

            item.Amount = amount;
            item.AccruedValue = item.Amount * item.UnitValue;
        }
        else if (string.IsNullOrWhiteSpace(e.NewTextValue))
        {
            item.Amount = 0;
            item.AccruedValue = 0;
        }

        RecalculateTotals();
    }
   
    private void RecalculateTotals()
    {
        var totalAccrued = _items.Sum(x => x.AccruedValue);
        var totalDeducted = _items.Sum(x => x.DeductedValue);
        var totalToPay = totalAccrued - totalDeducted;

        LblTotalAccrued.Text = $"TOTAL DEVENGADO: {totalAccrued:N2}";
        LblTotalDeducted.Text = $"TOTAL DEDUCIDO: {totalDeducted:N2}";
        LblTotalToPay.Text = $"TOTAL A PAGAR: {totalToPay:N2}";
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
            return;

        try
        {
            LblError.IsVisible = false;

            if (_items.Count == 0)
            {
                await DisplayAlertAsync("Validación", "No hay conceptos para guardar.", "Aceptar");
                return;
            }

            BtnSave.IsEnabled = false;
            LayoutSaving.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            if (_settlement != null)
            {
                await _viewModel.UpdateAsync(_items);
            }
            else
            {
                await _viewModel.CreateAsync(_items);
            }

            if (!string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            {
                await ShowErrorAsync();
                return;
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
        finally
        {
            BtnSave.IsEnabled = true;
            LayoutSaving.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
            return;

        await Navigation.PopAsync();
    }

    private async Task ShowErrorAsync()
    {
        if (string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            return;

        LblError.Text = _viewModel.ErrorMessage;
        LblError.IsVisible = true;

        await DisplayAlertAsync("Error", _viewModel.ErrorMessage, "Aceptar");
    }
}