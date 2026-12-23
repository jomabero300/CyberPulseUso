using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectOVLnpa;

public partial class DirectOVForm
{
    private List<DirectOVDTO> directOVDTO = new();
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
            await LoadDiretOVAsync();
        }
        finally
        {
            loading = false;
        }

    }

    private async Task LoadDiretOVAsync()
    {
        var responseHttp = await repository.GetAsync<List<DirectOVDTO>>("/api/directovs");

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);

            return;
        }

        directOVDTO = responseHttp.Response ?? new();
    }
  
    private async Task SaveUserAsync()
    {
        var model = directOVDTO.Select(x => new DirectOVDTO
        {
            Id = x.Id,
            DirectOVCId= x.DirectOVCId,
            StatuId = x.StatuId,
            Value = x.Value,
        }).ToList();

        var responseHttp = await repository.PostAsync($"/api/directovs/flis", model);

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