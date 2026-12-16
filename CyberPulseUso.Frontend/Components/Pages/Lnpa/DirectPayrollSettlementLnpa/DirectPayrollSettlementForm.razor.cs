using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Localization;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectPayrollSettlementLnpa;

public partial class DirectPayrollSettlementForm
{
    private EditContext editContext = null!;

    private StatuDTO selectedStatu = new();
    private List<StatuDTO>? status;
    private bool loading;
    private bool _disable;


    //private const double WithholdingPercentage = 10d;

    private double totalAccruedValue;
    private double totalDeductedValue;
    private double totalToPay => totalAccruedValue - totalDeductedValue;

    [EditorRequired, Parameter] public List<DirectPayrollSettlementDTO> directPayrollSettlementDTO { get; set; } = null!;
    [EditorRequired, Parameter] public EventCallback OnValidSubmit { get; set; }
    [EditorRequired, Parameter] public EventCallback ReturnAction { get; set; }

    [Inject] private IRepository Repository { get; set; } = null!;
    [Inject] private SweetAlertService SweetAlertService { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;
    public bool FormPostedSuccessfully { get; set; } = false;

    protected override void OnInitialized()
    {
        editContext = new(directPayrollSettlementDTO);
    }

    private async Task OnBeforeInternalNavigation(LocationChangingContext context)
    {
        var formwasEditad = editContext.IsModified();

        if (!formwasEditad || FormPostedSuccessfully)
        {
            return;
        }

        var result = await SweetAlertService.FireAsync(new SweetAlertOptions
        {
            Title = Localizer["Confirmation"],
            Text = Localizer["LeaveAndLoseChanges"],
            Icon = SweetAlertIcon.Warning,
            ShowCancelButton = true,
        });

        var confirm = !string.IsNullOrEmpty(result.Value);

        if (confirm)
        {
            return;
        }

        context.PreventNavigation();
    }

    private void AmountChanged(DirectPayrollSettlementDTO item, int value)
    {
        item.Amount = value;

        // Recalcular el valor devengado del registro
        item.AccruedValue = item.Amount * item.UnitValue;

        //// Notificar el cambio al EditContext
        //editContext.NotifyFieldChanged(
        //    new FieldIdentifier(item, nameof(item.Amount)));
        CalculateTotals();
        StateHasChanged();
    }

    private void CalculateTotals()
    {
        if (directPayrollSettlementDTO is null)
            return;

        // Total devengado
        totalAccruedValue = directPayrollSettlementDTO?.Sum(x => x.AccruedValue) ?? 0d;


        // Total deducido
        totalDeductedValue = directPayrollSettlementDTO?.Sum(x => x.DeductedValue) ?? 0d;
    }
}