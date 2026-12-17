using CyberPulseUso.Mobile.ViewModels.Lnpa;
using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.Entities.Lnpa;

namespace CyberPulseUso.Mobile.Views.Lnpa.DirectGroups;

public partial class DirectGroupFormPage : ContentPage
{
    private readonly DirectGroupsViewModel _viewModel;
    private readonly DirectGroup? _directGroup;
    private bool _initialized;
    public DirectGroupFormPage(DirectGroupsViewModel viewModel, DirectGroup? directGroup)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _directGroup = directGroup;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_initialized)
            return;

        _initialized = true;

        await LoadFormAsync();
    }

    private async Task LoadFormAsync()
    {
        try
        {
            LblError.IsVisible = false;

            if (_viewModel.Statuses.Count == 0)
            {
                await _viewModel.LoadAsync();
            }

            if (!string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            {
                await ShowErrorAsync();
                return;
            }

            PkrStatus.ItemsSource = _viewModel.Statuses.ToList();

            if (_directGroup != null)
            {
                LblTitle.Text = "Editar grupo directo";
                Title = "Editar grupo directo";

                TxtName.Text = _directGroup.Name;
                TxtDescription.Text = _directGroup.Description;

                PkrStatus.SelectedItem =
                    _viewModel.Statuses.FirstOrDefault(
                        x => x.Id == _directGroup.StatuId);

                PkrStatus.IsEnabled = true;
            }
            else
            {
                LblTitle.Text = "Nuevo grupo directo";
                Title = "Nuevo grupo directo";

                var activeStatus = _viewModel.Statuses.FirstOrDefault(
                    x => string.Equals(
                        x.Name,
                        "Activo",
                        StringComparison.OrdinalIgnoreCase));

                if (activeStatus == null)
                {
                    throw new InvalidOperationException(
                        "No se encontró el estado Activo.");
                }

                PkrStatus.SelectedItem = activeStatus;
                PkrStatus.IsEnabled = false;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                ex.Message,
                "Aceptar");
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
            return;

        try
        {
            LblError.IsVisible = false;

            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                await DisplayAlertAsync(
                    "Validación",
                    "Ingrese el nombre del grupo directo.",
                    "Aceptar");
                return;
            }

            if (TxtName.Text.Trim().Length > 80)
            {
                await DisplayAlertAsync(
                    "Validación",
                    "El nombre no puede superar los 80 caracteres.",
                    "Aceptar");
                return;
            }

            if (!string.IsNullOrWhiteSpace(TxtDescription.Text) &&
                TxtDescription.Text.Trim().Length > 80)
            {
                await DisplayAlertAsync(
                    "Validación",
                    "La descripción no puede superar los 80 caracteres.",
                    "Aceptar");
                return;
            }

            if (PkrStatus.SelectedItem is not Statu status)
            {
                await DisplayAlertAsync(
                    "Validación",
                    "Seleccione un estado.",
                    "Aceptar");
                return;
            }

            BtnSave.IsEnabled = false;
            LayoutSaving.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            if (_directGroup != null)
            {
                await _viewModel.UpdateAsync(
                    _directGroup.Id,
                    TxtName.Text,
                    TxtDescription.Text,
                    status.Id);
            }
            else
            {
                await _viewModel.CreateAsync(
                    TxtName.Text,
                    TxtDescription.Text);
            }

            if (!string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            {
                await ShowErrorAsync();
                return;
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                ex.Message,
                "Aceptar");
        }
        finally
        {
            BtnSave.IsEnabled = true;
            LayoutSaving.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        if (_viewModel.IsBusy)
            return;

        await Navigation.PopAsync();
    }

    private async Task ShowErrorAsync()
    {
        if (string.IsNullOrWhiteSpace(_viewModel.ErrorMessage))
            return;

        LblError.Text = _viewModel.ErrorMessage;
        LblError.IsVisible = true;

        await DisplayAlertAsync(
            "Error",
            _viewModel.ErrorMessage,
            "Aceptar");
    }
}