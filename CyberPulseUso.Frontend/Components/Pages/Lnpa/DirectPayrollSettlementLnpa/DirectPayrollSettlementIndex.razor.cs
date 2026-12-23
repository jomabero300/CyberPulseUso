using CyberPulseUso.Frontend.Components.Pages.Shared;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using MudBlazor;
using System.Net;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectPayrollSettlementLnpa;

public partial class DirectPayrollSettlementIndex
{
    private List<DirectPayrollSettlement>? DirectPayrollSettlements { get; set; }
    private MudTable<DirectPayrollSettlement> table = new();
    private readonly int[] pageSizeOptions = { 10, 25, 50, int.MaxValue };
    private int totalRecords = 0;
    private bool loading;
    private const string baseUrl = "api/directpayrollsettlements";
    private string infoFormat = "{first_item}-{last_item} => {all_items}";

    [Inject] private IRepository repository { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;
    [Inject] private NavigationManager NavigationManager { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] IJSRuntime JS { get; set; } = null!;


    [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;
    private string LoggedUserName { get; set; } = string.Empty;
    private string LoggedUserCharge { get; set; } = string.Empty;


    [Parameter, SupplyParameterFromForm] public string Filter { get; set; } = string.Empty;
    protected override async Task OnInitializedAsync()
    {
        await LoadTotalRecordsAsync();
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();

        var user = authState.User;

        var firstName = user.FindFirst("FirstName")?.Value ?? string.Empty;
        var lastName = user.FindFirst("LastName")?.Value ?? string.Empty;

        LoggedUserName = $"{firstName} {lastName}".Trim();
        LoggedUserCharge = user.FindFirst("ChargeName")?.Value ?? string.Empty;
    }


    private async Task LoadTotalRecordsAsync()
    {
        loading = true;

        var url = $"{baseUrl}/TotalRecordsPaginated";

        if (!string.IsNullOrWhiteSpace(Filter))
        {
            url += $"?filter={Filter}";
        }

        var responseHttp = await repository.GetAsync<int>(url);

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            Snackbar.Add(Localizer[message!], Severity.Error);
            return;
        }

        totalRecords = responseHttp.Response;

        loading = false;
    }

    private async Task<TableData<DirectPayrollSettlement>> LoadListAsync(TableState state, CancellationToken cancellationToken)
    {
        int page = state.Page + 1;

        int pageSize = state.PageSize;

        var url = $"{baseUrl}/paginated/?page={page}&recordsnumber={pageSize}";

        if (!string.IsNullOrWhiteSpace(Filter))
        {
            url += $"&filter={Filter}";
        }

        var responseHttp = await repository.GetAsync<List<DirectPayrollSettlement>>(url);

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();

            Snackbar.Add(Localizer[message!], Severity.Error);

            return new TableData<DirectPayrollSettlement> { Items = [], TotalItems = 0 };
        }

        if (responseHttp.Response == null)
        {
            return new TableData<DirectPayrollSettlement> { Items = [], TotalItems = 0 };
        }

        return new TableData<DirectPayrollSettlement>
        {
            Items = responseHttp.Response,

            TotalItems = totalRecords
        };
    }

    private async Task SetFilterValue(string value)
    {
        Filter = value;

        await LoadTotalRecordsAsync();

        await table.ReloadServerData();
    }
    private async Task ShowModalAsync(int id = 0, string _date = "", string UserId = "", bool isEdit = false)
    {
        var options = new DialogOptions() { CloseOnEscapeKey = true, CloseButton = false, BackdropClick = false, MaxWidth = MaxWidth.Medium };

        IDialogReference? dialog;


        var title = isEdit
            ? $"{Localizer["Edit"]} {Localizer["PayrollSettlement"]}"
            : $"{Localizer["New"]} {Localizer["PayrollSettlement"]}";


        if (isEdit)
        {
            var parameters = new DialogParameters
                {
                    { "UserId", UserId },
                    { "Date", DateTime.Parse(_date) },
                    { "ChargeId", id},
                    { "DialogTitle", title },
                    { "ChargeName", LoggedUserCharge  },
                    { "OperatorName", LoggedUserName },
                    { "WithholdingPercentage",5d},
                    { "HealthAndPensionDeductions",3d}
                };

            dialog = await DialogService.ShowAsync<DirectPayrollSettlementEdit>(title, parameters, options);
        }
        else
        {

            var parameters = new DialogParameters
                {
                    { "DialogTitle", title },
                    { "ChargeName", LoggedUserCharge },
                    { "OperatorName", LoggedUserName},
                    { "WithholdingPercentage",5d},
                    { "HealthAndPensionDeductions",3d}
                };

            dialog = await DialogService.ShowAsync<DirectPayrollSettlementCreate>(title, parameters, options);
        }

        var result = await dialog.Result;

        if (result is { Canceled: false })
        {
            await LoadTotalRecordsAsync();

            await table.ReloadServerData();
        }
    }
    private async Task DeleteAsync(DirectPayrollSettlement entity)
    {
        var parameters = new DialogParameters
        {
            { "Message", string.Format(Localizer["DeleteConfirm"], Localizer["PayrollSettlement"], entity.Id) }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.ExtraSmall, CloseOnEscapeKey = true };

        var dialog = await DialogService.ShowAsync<ConfirmDialog>(Localizer["Confirmation"], parameters, options);

        var result = await dialog.Result;

        if (result!.Canceled)
        {
            return;
        }

        var formattedDate = Uri.EscapeDataString(entity.Date.ToString("yyyy-MM-ddTHH:mm:ss"));

        var url = $"{baseUrl}/full/?chargeid={entity.ChargeId}&date={formattedDate}";

        var responseHttp = await repository.DeleteAsync(url);


        if (responseHttp.Error)
        {
            if (responseHttp.HttpResponseMessage.StatusCode == HttpStatusCode.NotFound)
            {
                NavigationManager.NavigateTo("/directpayrollsettlements");
            }
            else
            {
                var message = await responseHttp.GetErrorMessageAsync();
                Snackbar.Add(Localizer[message!], Severity.Error);
            }
            return;
        }

        await LoadTotalRecordsAsync();

        await table.ReloadServerData();

        Snackbar.Add(Localizer["RecordDeletedOk"], Severity.Success);
    }

    private async Task GeneReportAsync(DirectPayrollSettlement entity)
    {
        int id = entity.ChargeId;
        string userid = entity.UserId!;
        string fecha = entity.Date.ToString("yyyy-MM-ddTHH:mm:ss");
        var response = await repository.GetBytesAsync($"api/directpayrollSettlements/generarpdf/{fecha}/{id}/{userid}");

        if (response.Error || response.Response == null)
        {
            return;
        }

        await JS.InvokeVoidAsync("displayPdf", response.Response);
    }
}