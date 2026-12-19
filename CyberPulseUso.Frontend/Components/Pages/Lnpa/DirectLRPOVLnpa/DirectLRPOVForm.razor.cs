using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectLRPOVLnpa;

public partial class DirectLRPOVForm
{
    private List<DirectLRPOVDTO> directLRPOVDTO = new();
    private bool loading = true;

    [Inject] private NavigationManager navigationManager { get; set; } = null!;
    [Inject] private SweetAlertService SweetAlertService { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private IRepository repository { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;


    protected override async Task OnInitializedAsync()
    {
        try
        {
            await LoadDirectLRPOVAsync();
        }
        finally
        {
            loading = false;
        }
    }


    private async Task LoadDirectLRPOVAsync()
    {
        var responseHttp = await repository.GetAsync<List<DirectLRPOVDTO>>("/api/directlrpovs");

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);

            return;
        }

        directLRPOVDTO = responseHttp.Response ?? new();
    }


    private async Task SaveUserAsync()
    {

        var model = directLRPOVDTO.Select(x => new DirectLRPOVDTO
        {
            Id=x.Id,
            DLRPId=x.DLRPId,
            Value=x.Value,
            StatuId=x.StatuId,
            DLRP=x.DLRP,
            Statu=x.Statu,
        }).ToList();

        var responseHttp = await repository.PostAsync("/api/directlrpovs/full", model);

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            Snackbar.Add(Localizer[message!], Severity.Error);

            return;
        }


        Snackbar.Add(Localizer["RecordSavedOk"], Severity.Success);
        navigationManager.NavigateTo("/");
    }

    private void ReturnAction()
    {
        navigationManager.NavigateTo("/");
    }
}