using CyberPulseUso.Mobile.Services.Interfaces;
using CyberPulseUso.Mobile.ViewModels.Lnpa;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CyberPulseUso.Mobile.Views.Lnpa.DirectPayrollSettlementNs;

public partial class DirectPayrollSettlementCreatePage : ContentPage
{
    public ObservableCollection<DirectPayrollSettlementItemViewModel> DirectPayrollSettlementItems { get; }

    private readonly List<DirectPayrollSettlementDTO> _settlements;
    private readonly DirectPayrollSettlementViewModel _viewModel;
    private readonly ITokenService _tokenService;
    private readonly Dictionary<int, Entry> _amountEntries = new();

    public double TotalAccruedValue { get; private set; }
    public double TotalDeductedValue { get; private set; }
    public double TotalToPay { get; private set; }
    public DirectPayrollSettlementCreatePage(List<DirectPayrollSettlementDTO> directPayrollSettlements, DirectPayrollSettlementViewModel viewModel, ITokenService tokenService)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _settlements = directPayrollSettlements;
        _tokenService = tokenService;
        DirectPayrollSettlementItems = new ObservableCollection<DirectPayrollSettlementItemViewModel>(
                    _settlements.Select(x =>
                        new DirectPayrollSettlementItemViewModel(x, Recalculate)));
                            

        BindingContext = this;

        Recalculate();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var session = await _tokenService.GetUserSessionAsync();

        if (session is null)
            return;

        DateValueLabel.Text = DateTime.Now.ToString("dd/MM/yyyy");
        WorkerNameValueLabel.Text = session.FullName;
        ChargeNameValueLabel.Text = session.ChargeName;
    }

    private void Recalculate()
    {
        foreach (var item in DirectPayrollSettlementItems)
        {
            item.AccruedValue = item.Amount * item.UnitValue;
        }

        double totalAccruedValue = DirectPayrollSettlementItems.Sum(x => x.AccruedValue);

        var otherPaymentsConcept = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 17);
        if (otherPaymentsConcept is not null)
            otherPaymentsConcept.AccruedValue = otherPaymentsConcept.Amount;

        var otherDeductionsConcept = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 18);
        if (otherDeductionsConcept is not null)
            otherDeductionsConcept.AccruedValue = otherDeductionsConcept.Amount;

        var withholdingConcept = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 19);
        if (withholdingConcept is not null)
            withholdingConcept.DeductedValue = totalAccruedValue * withholdingConcept.Amount / 100d;

        var healthConcept = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 20);
        if (healthConcept is not null)
            healthConcept.DeductedValue = totalAccruedValue * healthConcept.Amount / 100d;

        var pensionConcept = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 21);
        if (pensionConcept is not null)
            pensionConcept.DeductedValue = totalAccruedValue * pensionConcept.Amount / 100d;

        var currentDailyBaseSalary = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 1);

        var unionDuesDeduction = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 22);
        if (unionDuesDeduction is not null && currentDailyBaseSalary is not null)
        {
            unionDuesDeduction.DeductedValue =
                currentDailyBaseSalary.Amount *
                currentDailyBaseSalary.UnitValue *
                unionDuesDeduction.Amount / 100d;
        }

        var solidarityDiscount = DirectPayrollSettlementItems.FirstOrDefault(x => x.DirectPayrollConceptId == 23);
        if (solidarityDiscount is not null && currentDailyBaseSalary is not null)
        {
            solidarityDiscount.DeductedValue =
                currentDailyBaseSalary.Amount *
                currentDailyBaseSalary.UnitValue *
                solidarityDiscount.Amount / 100d;
        }

        TotalAccruedValue = DirectPayrollSettlementItems.Sum(x => x.AccruedValue);
        TotalDeductedValue = DirectPayrollSettlementItems.Sum(x => x.DeductedValue);
        TotalToPay = TotalAccruedValue - TotalDeductedValue;

        OnPropertyChanged(nameof(TotalAccruedValue));
        OnPropertyChanged(nameof(TotalDeductedValue));
        OnPropertyChanged(nameof(TotalToPay));
    }

    private async Task SaveAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            if (!await ValidateRequiredDeductions())
                return;

            var response = await _viewModel.CreateFullAsync(_settlements);

            if (response is not null)
            {
                await DisplayAlertAsync(
                    "Liquidación directa",
                    "La liquidación directa se creó correctamente.",
                    "Aceptar");

                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync(
                    "Error",
                    string.IsNullOrWhiteSpace(_viewModel.ErrorMessage)
                        ? "No fue posible crear la liquidación directa."
                        : _viewModel.ErrorMessage,
                    "Aceptar");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "Aceptar");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        await SaveAsync();
    }

    private async Task<bool> ValidateRequiredDeductions()
    {
        int[] requiredConcepts = { 19, 20, 21, 22, 23 };

        var invalidDeductions = requiredConcepts
            .Select(id => _settlements.FirstOrDefault(
                x => x.DirectPayrollConceptId == id))
            .Where(x => x is null || x.DeductedValue <= 0)
            .ToList();

        if (invalidDeductions.Count == 0)
            return true;

        var names = invalidDeductions
            .Select(x => x?.Name ?? "Concepto no disponible")
            .ToList();

        await DisplayAlertAsync(
            "Validación de liquidación",
            "Los siguientes conceptos deben tener una deducción superior a cero:\n\n" +
            string.Join("\n", names),
            "Aceptar");

        var firstInvalid = invalidDeductions[0];

        if (firstInvalid is not null &&
            _amountEntries.TryGetValue(
                firstInvalid.DirectPayrollConceptId, out var entry))
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await PayrollScrollView.ScrollToAsync(
                    entry,
                    ScrollToPosition.MakeVisible,
                    true);

                entry.Focus();
            });
        }

        return false;
    }

    private void OnAmountEntryLoaded(object? sender, EventArgs e)
    {
        if (sender is Entry entry &&
            entry.BindingContext is DirectPayrollSettlementItemViewModel item)
        {
            _amountEntries[item.DirectPayrollConceptId] = entry;
        }
    }
}

public class DirectPayrollSettlementItemViewModel : INotifyPropertyChanged
{
    private readonly DirectPayrollSettlementDTO _settlement;
    private readonly Action _onAmountChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    public DirectPayrollSettlementItemViewModel(DirectPayrollSettlementDTO settlement,Action onAmountChanged)
    {
        _settlement = settlement;
        _onAmountChanged = onAmountChanged;
    }

    public int DirectPayrollConceptId => _settlement.DirectPayrollConceptId;

    public string? Name => _settlement.Name;

    public int Amount
    {
        get => _settlement.Amount;
        set
        {
            if (_settlement.Amount == value)
                return;

            _settlement.Amount = value;

            OnPropertyChanged();
            _onAmountChanged();
        }
    }

    public double UnitValue => _settlement.UnitValue;

    public double AccruedValue
    {
        get => _settlement.AccruedValue;
        set
        {
            if (_settlement.AccruedValue == value)
                return;

            _settlement.AccruedValue = value;
            OnPropertyChanged();
        }
    }

    public double DeductedValue
    {
        get => _settlement.DeductedValue;
        set
        {
            if (_settlement.DeductedValue == value)
                return;

            _settlement.DeductedValue = value;
            OnPropertyChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}