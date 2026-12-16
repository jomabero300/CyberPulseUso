using CurrieTechnologies.Razor.SweetAlert2;
using CyberPulseUso.Frontend.Repositories;
using CyberPulseUso.Shared.EntitiesDTO.Gene;
using CyberPulseUso.Shared.EntitiesDTO.Lnpa;
using CyberPulseUso.Shared.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Localization;

namespace CyberPulseUso.Frontend.Components.Pages.Lnpa.DirectLRPVLnpa;

public partial class DirectLRPVForm
{
    private EditContext editContext = null!;

    private DirectLRPDTO selectedLRP = new();
    private List<DirectLRPDTO>? lrps;

    private DirectGroupDTO selectedDirectGroup = new();
    private List<DirectGroupDTO>? directGroups;

    private StatuDTO selectedStatu = new();
    private List<StatuDTO>? status;

    private bool loading;
    private bool _disable;

    [EditorRequired, Parameter] public DirectLRPVDTO DirectLRPVDTO { get; set; } = null!;
    [EditorRequired, Parameter] public EventCallback OnValidSubmit { get; set; }
    [EditorRequired, Parameter] public EventCallback ReturnAction { get; set; }

    [Inject] private IRepository Repository { get; set; } = null!;
    [Inject] private SweetAlertService SweetAlertService { get; set; } = null!;
    [Inject] private IStringLocalizer<Literals> Localizer { get; set; } = null!;
    public bool FormPostedSuccessfully { get; set; } = false;

    protected override void OnInitialized()
    {
        editContext = new(DirectLRPVDTO);
    }
    protected override async Task OnInitializedAsync()
    {
        loading = true;

        await LoadStatusAsync();
        await LoadDirectGroupsAsync();
        await LoadDirectLrpsAsync();

        if (DirectLRPVDTO.Id > 0)
        {
            selectedDirectGroup = directGroups!.FirstOrDefault(x => x.Id == DirectLRPVDTO.DirectGroupId)!;
            DirectLRPVDTO.DirectGroup = selectedDirectGroup;
            
            selectedLRP = lrps!.FirstOrDefault(x => x.Id == DirectLRPVDTO.DLRPId)!;
            DirectLRPVDTO.DLRP = selectedLRP;

            selectedStatu = status!.FirstOrDefault(x => x.Id == DirectLRPVDTO.StatuId)!;
        }
        else
        {

            selectedDirectGroup = null!;
            DirectLRPVDTO.DLRP = null;
            DirectLRPVDTO.DirectGroupId = 0;

            selectedLRP = null!;
            DirectLRPVDTO.DLRP = null;
            DirectLRPVDTO.DLRPId = 0;

            _disable = true;
            selectedStatu = status!.FirstOrDefault(x => x.Name == "Activo")!;
        }

        DirectLRPVDTO.Statu = selectedStatu;
        DirectLRPVDTO.StatuId = selectedStatu.Id;

        editContext = new(DirectLRPVDTO);

        loading = false;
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

    private async Task LoadStatusAsync()
    {
        var responseHttp = await Repository.GetAsync<List<StatuDTO>>("/api/status/combo/0");

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();
            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);
            return;
        }

        status = responseHttp.Response;
    }
    private async Task<IEnumerable<StatuDTO>> SearchStatu(string searchText, CancellationToken cancellationToken)
    {
        await Task.Delay(5);
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return status!;
        }

        return status!
            .Where(x => x.Name.Contains(searchText, StringComparison.InvariantCultureIgnoreCase))
            .ToList();
    }
    private void StatuChanged(StatuDTO entity)
    {
        selectedStatu = entity;
        DirectLRPVDTO.StatuId = entity.Id;
        DirectLRPVDTO.Statu = entity;
    }

    private async Task LoadDirectGroupsAsync()
    {
        var responseHttp = await Repository.GetAsync<List<DirectGroupDTO>>("/api/directgroups/combo");

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();
            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);
            return;
        }

        directGroups = responseHttp.Response!;
    }
    private async Task<IEnumerable<DirectGroupDTO>> SearchGroup(string searchText, CancellationToken cancellationToken)
    {
        await Task.Delay(5);
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return directGroups!;
        }

        return directGroups!
            .Where(x => x.Name!.Contains(searchText, StringComparison.InvariantCultureIgnoreCase))
            .ToList();
    }
    private void DirectGroupChanged(DirectGroupDTO entity)
    {
        selectedDirectGroup = entity;
        DirectLRPVDTO.DirectGroupId = entity.Id;
        DirectLRPVDTO.DirectGroup = entity;
    }

    private async Task LoadDirectLrpsAsync()
    {
        var responseHttp = await Repository.GetAsync<List<DirectLRPDTO>>("/api/directlrps/combo");

        if (responseHttp.Error)
        {
            var message = await responseHttp.GetErrorMessageAsync();
            await SweetAlertService.FireAsync("Error", message, SweetAlertIcon.Error);
            return;
        }

        lrps = responseHttp.Response!;
    }
    private async Task<IEnumerable<DirectLRPDTO>> SearchLRP(string searchText, CancellationToken cancellationToken)
    {
        await Task.Delay(5);
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return lrps!;
        }

        return lrps!
            .Where(x => x.Name!.Contains(searchText, StringComparison.InvariantCultureIgnoreCase))
            .ToList();
    }
    private void LRPChanged(DirectLRPDTO entity)
    {
        selectedLRP = entity;
        DirectLRPVDTO.DLRPId = entity.Id;
        DirectLRPVDTO.DLRP= entity;
    }

}