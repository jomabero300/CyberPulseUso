using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectPayrollSettlementLnpa;

public partial class DirectPayrollSettlementCreate
{
    private DirectPayrollSettlementForm? DirectPayrollSettlementFormRef;
    private List<DirectPayrollSettlementDTO> directPayrollSettlementDTO = new();


    [Parameter] public double WithholdingPercentage { get; set; }
    [Parameter] public double HealthAndPensionDeductions { get; set; }


    [Parameter] public string DialogTitle { get; set; } = string.Empty;
    [Parameter] public string ChargeName { get; set; } = string.Empty;
    [Parameter] public string OperatorName { get; set; } = string.Empty;

    [Inject] private SweetAlertService SweetAlertService { get; set; } = null!;
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Inject] private IRepository Repository { get; set; } = null!;
    [Inject] private ISqlInjValRepository _sqlValidator { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        await LoadDirectPayrollSettlementsAsync();
    }

    private async Task LoadDirectPayrollSettlementsAsync()
    {
        var responseHttp = await Repository.GetAsync<List<DirectPayrollSettlementDTO>>("/api/directpayrollsettlements/sett");


        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();
            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);
            return;
        }
        directPayrollSettlementDTO.Clear();
        directPayrollSettlementDTO.AddRange(responseHttp.Response!);
    }

    private async Task CreateAsync()
    {
        var responseHttp = await Repository.PostAsync("/api/directpayrollsettlements/full", directPayrollSettlementDTO);

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();
            Snackbar.Add(Localizer[message!], Severity.Error);
            return;
        }

        MudDialog.Close(DialogResult.Ok(true));

        Snackbar.Add(Localizer["RecordCreateOk"], Severity.Success);

    }
    private void Return()
    {
        DirectPayrollSettlementFormRef!.FormPostedSuccessfully = true;
        MudDialog.Cancel();
    }
}