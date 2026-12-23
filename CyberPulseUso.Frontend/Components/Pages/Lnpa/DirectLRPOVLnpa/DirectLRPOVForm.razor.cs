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
    private Dictionary<int, double> originalValues = new(); // Snapshot del valor inicial por Id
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

        originalValues = directLRPOVDTO.ToDictionary(x => x.Id, x => x.Value);
    }


    private async Task SaveUserAsync()
    {
        var modifiedItems = GetModifiedItems();

        bool indiEsta=modifiedItems.Count == 0?false:true;

        var model = directLRPOVDTO.Select(x => new DirectLRPOVDTO
        {
            Id=x.Id,
            DLRPId=x.DLRPId,
            Value=x.Value,
            StatuId=x.StatuId,
        }).ToList();

        var responseHttp = await repository.PostAsync($"/api/directlrpovs/full/{indiEsta}", model);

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


    //private bool HasChanges()
    //{
    //    if (directLRPOVDTO.Count != originalValues.Count)
    //        return true;

    //    foreach (var item in directLRPOVDTO)
    //    {
    //        if (!originalValues.TryGetValue(item.Id, out var originalValue))
    //            return true;

    //        // Tolerancia para double (evita falsos positivos por punto flotante)
    //        if (Math.Abs(item.Value - originalValue) > 1e-9)
    //            return true;
    //    }

    //    return false;
    //}

    private List<DirectLRPOVDTO> GetModifiedItems()
    {
        return directLRPOVDTO
            .Where(item =>
                !originalValues.TryGetValue(item.Id, out var originalValue) ||
                Math.Abs(item.Value - originalValue) > 1e-9)
            .Select(item => new DirectLRPOVDTO
            {
                Id = item.Id,
                DLRPId = item.Id,
                StatuId = item.StatuId,
                Value = item.Value
            })
            .ToList();
    }
}