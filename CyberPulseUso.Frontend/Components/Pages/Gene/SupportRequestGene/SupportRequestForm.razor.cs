using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Frontend.Services;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using MudBlazor;

namespace CyberPulseUso.Frontend.Components.Pages.Gene.SupportRequestGene;

public partial class SupportRequestForm
{
    private SupportRequestDTO? SupportRequestDTO = new() {StatuId=1,CreatedAt=DateTime.UtcNow };
    private string? titleLabel;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ILoginService LogInService { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private SweetAlertService SweetAlertService { get; set; } = null!;
    [Inject] private IRepository Repository { get; set; } = null!;
    [Inject] private ISqlInjValRepository _sqlValidator { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;
    [Parameter, SupplyParameterFromQuery] public bool IsAdmin { get; set; }

    private void ReturnAction()
    {
        NavigationManager.NavigateTo("/");
    }

    private async Task CreateUserAsync()
    {

        if (_sqlValidator.HasSqlInjection(SupportRequestDTO!.Email!) ||
            _sqlValidator.HasSqlInjection(SupportRequestDTO.Name!) ||
            _sqlValidator.HasSqlInjection(SupportRequestDTO.Message!) ||
            _sqlValidator.HasSqlInjection(SupportRequestDTO.Subject!))
        {
            //Datos del formulario no v lidos
            Snackbar.Add(Localizer["ERR010"], Severity.Error);
            return;
        }


        var responseHttp = await Repository.PostAsync<SupportRequestDTO>("/api/supportrequests/full", SupportRequestDTO);

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            if (message!.Contains("DuplicateUserName"))
            {
                Snackbar.Add(Localizer["EmailAlreadyExists"], Severity.Error);
                return;
            }
            if (message!.Contains("EmailDomainInvalid"))
            {
                Snackbar.Add(Localizer["EmailDomainInvalid"], Severity.Error);
                return;
            }

            Snackbar.Add(Localizer[message], Severity.Error);

            return;
        }

        NavigationManager.NavigateTo("/");
        await SweetAlertService.FireAsync(new SweetAlertOptions
        {
            Title = Localizer["Confirmation"],
            Text = Localizer["SendEmailConfirmationMessage"],
            Icon = SweetAlertIcon.Info,
        });
    }
}