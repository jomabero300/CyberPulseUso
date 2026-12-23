using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.FacebookNewsItemLnpa;

public partial class FacebookNewsItemCreate
{
    private FacebookNewsItemForm? FacebookNewsItemFormRef;
    private FacebookNewsItemDTO facebookNewsItemDTO = new();
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Inject] private IRepository Repository { get; set; } = null!;
    [Inject] private ISqlInjValRepository _sqlValidator { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;


    private async Task CreateAsync()
    {
        if (_sqlValidator.HasSqlInjection(facebookNewsItemDTO!.Title!) || _sqlValidator.HasSqlInjection(facebookNewsItemDTO!.FacebookUrl!))
        {
            Snackbar.Add(Localizer["ERR010"], Severity.Error);
            return;
        }
        var responseHttp = await Repository.PostAsync("/api/facebooknewsitems/full", facebookNewsItemDTO);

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
        FacebookNewsItemFormRef!.FormPostedSuccessfully = true;
        MudDialog.Cancel();
    }

}