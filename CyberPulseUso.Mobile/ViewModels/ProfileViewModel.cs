using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CyberPulseUso.Mobile.Configuration;
using CyberPulseUso.Mobile.Services.Interfaces;
using CyberPulseUso.Shared.Entities.Gene;
using CyberPulseUso.Shared.Entities.Lnpa;
using CyberPulseUso.Shared.Enums;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace CyberPulseUso.Mobile.ViewModels;

public sealed record UserTypeOption(UserType Value, string DisplayName);

public partial class ProfileViewModel : ObservableObject
{
    private readonly IApiRepository _repository;
    private readonly IAuthenticationService _authenticationService;
    private readonly ITokenService _tokenService;

    private bool _isLoadingProfile;

    private User _user = new();
    public User User
    {
        get => _user;
        set => SetProperty(ref _user, value);
    }

    // --- ROL (UserType) ---
    private ObservableCollection<UserTypeOption> roles = new();
    public ObservableCollection<UserTypeOption> Roles
    {
        get => roles;
        set => SetProperty(ref roles, value);
    }

    private ObservableCollection<UserTypeOption> filteredRoles = new();
    public ObservableCollection<UserTypeOption> FilteredRoles
    {
        get => filteredRoles;
        set => SetProperty(ref filteredRoles, value);
    }

    private string roleFilter = string.Empty;
    public string RoleFilter
    {
        get => roleFilter;
        set
        {
            if (SetProperty(ref roleFilter, value))
                FilterRoles();
        }
    }

    private bool isRoleListVisible;
    public bool IsRoleListVisible
    {
        get => isRoleListVisible;
        set => SetProperty(ref isRoleListVisible, value);
    }

    private string roleDisplay = "--Seleccionar un Rol--";
    public string RoleDisplay
    {
        get => roleDisplay;
        set => SetProperty(ref roleDisplay, value);
    }

    private UserTypeOption? selectedRole;
    public UserTypeOption? SelectedRole
    {
        get => selectedRole;
        set
        {
            if (!SetProperty(ref selectedRole, value))
                return;

            RoleDisplay = value?.DisplayName ?? "--Seleccionar un Rol--";
            RoleFilter = string.Empty;
            IsRoleListVisible = false;
            OnPropertyChanged(nameof(IsDirectorRole));

            if (!_isLoadingProfile)
                _ = HandleRoleChangedAsync(value?.Value);
        }
    }

    public bool IsDirectorRole =>
        SelectedRole?.Value == UserType.Dire;

    // --- PAÍS ---
    private ObservableCollection<Country> countries = new();
    public ObservableCollection<Country> Countries
    {
        get => countries;
        set => SetProperty(ref countries, value);
    }

    private ObservableCollection<Country> filteredCountries = new();
    public ObservableCollection<Country> FilteredCountries
    {
        get => filteredCountries;
        set => SetProperty(ref filteredCountries, value);
    }

    private string countryFilter = string.Empty;
    public string CountryFilter
    {
        get => countryFilter;
        set
        {
            if (SetProperty(ref countryFilter, value))
                FilterCountries();
        }
    }

    private bool isCountryListVisible;
    public bool IsCountryListVisible
    {
        get => isCountryListVisible;
        set => SetProperty(ref isCountryListVisible, value);
    }

    private string countryDisplay = "Seleccione un país";
    public string CountryDisplay
    {
        get => countryDisplay;
        set => SetProperty(ref countryDisplay, value);
    }

    private Country? selectedCountry;
    public Country? SelectedCountry
    {
        get => selectedCountry;
        set
        {
            if (SetProperty(ref selectedCountry, value) && value != null)
            {
                CountryDisplay = value.Name;
                CountryFilter = string.Empty;
                IsCountryListVisible = false;
            }
        }
    }

    // --- CARGO ---
    private ObservableCollection<Charge> charges = new();
    public ObservableCollection<Charge> Charges
    {
        get => charges;
        set => SetProperty(ref charges, value);
    }

    private ObservableCollection<Charge> filteredCharges = new();
    public ObservableCollection<Charge> FilteredCharges
    {
        get => filteredCharges;
        set => SetProperty(ref filteredCharges, value);
    }

    private string chargeFilter = string.Empty;
    public string ChargeFilter
    {
        get => chargeFilter;
        set
        {
            if (SetProperty(ref chargeFilter, value))
                FilterCharges();
        }
    }

    private bool isChargeListVisible;
    public bool IsChargeListVisible
    {
        get => isChargeListVisible;
        set => SetProperty(ref isChargeListVisible, value);
    }

    private string chargeDisplay = "Seleccione un cargo";
    public string ChargeDisplay
    {
        get => chargeDisplay;
        set => SetProperty(ref chargeDisplay, value);
    }

    private Charge? selectedCharge;
    public Charge? SelectedCharge
    {
        get => selectedCharge;
        set
        {
            if (!SetProperty(ref selectedCharge, value))
                return;

            ChargeDisplay = value?.Name ?? "Seleccione un cargo";
            ChargeFilter = string.Empty;
            IsChargeListVisible = false;

            if (!_isLoadingProfile)
                _ = HandleChargeChangedAsync(value);
        }
    }

    // --- GRUPO DIRECTO ---
    private ObservableCollection<DirectGroup> directGroups = new();
    public ObservableCollection<DirectGroup> DirectGroups
    {
        get => directGroups;
        set => SetProperty(ref directGroups, value);
    }

    private ObservableCollection<DirectGroup> filteredDirectGroups = new();
    public ObservableCollection<DirectGroup> FilteredDirectGroups
    {
        get => filteredDirectGroups;
        set => SetProperty(ref filteredDirectGroups, value);
    }

    private string directGroupFilter = string.Empty;
    public string DirectGroupFilter
    {
        get => directGroupFilter;
        set
        {
            if (SetProperty(ref directGroupFilter, value))
                FilterDirectGroups();
        }
    }

    private bool isDirectGroupListVisible;
    public bool IsDirectGroupListVisible
    {
        get => isDirectGroupListVisible;
        set => SetProperty(ref isDirectGroupListVisible, value);
    }

    private string directGroupDisplay = "Seleccione un grupo directo";
    public string DirectGroupDisplay
    {
        get => directGroupDisplay;
        set => SetProperty(ref directGroupDisplay, value);
    }

    private DirectGroup? selectedDirectGroup;
    public DirectGroup? SelectedDirectGroup
    {
        get => selectedDirectGroup;
        set
        {
            if (SetProperty(ref selectedDirectGroup, value) && value != null)
            {
                DirectGroupDisplay = value.Name!;
                DirectGroupFilter = string.Empty;
                IsDirectGroupListVisible = false;
            }
        }
    }

    // --- OTROS ---
    private string? imageUrl;
    public string? ImageUrl
    {
        get => imageUrl;
        set => SetProperty(ref imageUrl, value);
    }

    private string errorMessage = string.Empty;
    public string ErrorMessage
    {
        get => errorMessage;
        set => SetProperty(ref errorMessage, value);
    }

    private bool isBusy;
    public bool IsBusy
    {
        get => isBusy;
        set => SetProperty(ref isBusy, value);
    }

    private ImageSource? profileImage;
    public ImageSource? ProfileImage
    {
        get => profileImage;
        set => SetProperty(ref profileImage, value);
    }

    public ProfileViewModel(
        IApiRepository repository,
        ITokenService tokenService,
        IAuthenticationService authenticationService)
    {
        _repository = repository;
        _tokenService = tokenService;
        _authenticationService = authenticationService;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            _isLoadingProfile = true;
            ErrorMessage = string.Empty;

            // 1. Consultar usuario autenticado.
            var user = await _repository.GetAsync<User>("api/accounts");

            if (user is null)
            {
                ErrorMessage = "No fue posible consultar el perfil.";
                return;
            }

            User = user;
            LoadProfileImage();

            // 2. Cargar opciones de Rol (solo Dire y work) y seleccionar el actual si existe.
            LoadRoleOptions(User.UserType);

            // 3. Cargar países y seleccionar el actual.
            var countriesResponse =
                await _repository.GetAsync<ObservableCollection<Country>>(
                    "api/countries/combo");
            Countries = countriesResponse ?? new ObservableCollection<Country>();
            FilteredCountries = new ObservableCollection<Country>(Countries);

            SelectedCountry = Countries.FirstOrDefault(x => x.Id == User.CountryId);
            CountryDisplay = SelectedCountry?.Name ?? "Seleccione un país";

            // 4. Cargar cargos solo si hay un rol seleccionado.
            if (SelectedRole is not null)
            {
                await LoadChargesByRoleAsync(SelectedRole.Value, User.ChargeId);
            }
            else
            {
                ClearCharges();
            }

            OnPropertyChanged(nameof(IsDirectorRole));

            // 5. Cargar grupos directos solo si el rol es Dire y hay un cargo seleccionado.
            if (IsDirectorRole && SelectedCharge is not null)
            {
                await LoadDirectGroupsByChargeAsync(SelectedCharge.Id, User.DirectGroupId);
            }
            else
            {
                ClearDirectGroups();
            }

            // 6. Mostrar fotografía actual.
            ImageUrl = !string.IsNullOrWhiteSpace(User.Photo)
                ? $"data:image/jpeg;base64,{User.Photo}"
                : null;
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"Error cargando perfil: {ex}");
            ErrorMessage = "No fue posible cargar la información del perfil.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error inesperado: {ex}");
            ErrorMessage = "Ocurrió un error al consultar el perfil.";
        }
        finally
        {
            _isLoadingProfile = false;
            IsBusy = false;
        }
    }

    private async Task HandleChargeChangedAsync(Charge? newCharge)
    {
        ClearDirectGroups();

        // Solo consultar si el rol es Dire y hay un cargo seleccionado.
        if (!IsDirectorRole || newCharge is null)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            await LoadDirectGroupsByChargeAsync(newCharge.Id, selectedDirectGroupId: null);
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"Error cargando grupos directos: {ex}");
            ErrorMessage = "No fue posible cargar los grupos directos.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error inesperado cargando grupos directos: {ex}");
            ErrorMessage = "Ocurrió un error al consultar los grupos directos.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadDirectGroupsByChargeAsync(int chargeId, int? selectedDirectGroupId)
    {
        var directGroupsResponse =
            await _repository.GetAsync<ObservableCollection<DirectGroup>>(
                $"api/directgroups/combo/{chargeId}");

        DirectGroups = directGroupsResponse ?? new ObservableCollection<DirectGroup>();
        FilteredDirectGroups = new ObservableCollection<DirectGroup>(DirectGroups);

        SelectedDirectGroup = selectedDirectGroupId.HasValue
            ? DirectGroups.FirstOrDefault(x => x.Id == selectedDirectGroupId.Value)
            : null;

        DirectGroupDisplay = SelectedDirectGroup?.Name ?? "Seleccione un grupo directo";
    }



    private void LoadRoleOptions(UserType? currentUserType)
    {
        Roles = new ObservableCollection<UserTypeOption>
        {
            new(UserType.Dire, UserType.Dire.GetDisplayName()),
            new(UserType.work, UserType.work.GetDisplayName())
        };

        FilteredRoles = new ObservableCollection<UserTypeOption>(Roles);

        SelectedRole = currentUserType is UserType.Dire or UserType.work
            ? Roles.FirstOrDefault(r => r.Value == currentUserType.Value)
            : null;

        RoleDisplay = SelectedRole?.DisplayName ?? "--Seleccionar un Rol--";
    }

    private async Task HandleRoleChangedAsync(UserType? newRole)
    {
        // Limpiar selección previa de Cargo y Grupo directo.
        ClearCharges();

        if (newRole != UserType.Dire)
            ClearDirectGroups();

        // Si se quitó el rol, no consultar la API.
        if (newRole is null)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            await LoadChargesByRoleAsync(newRole.Value, selectedChargeId: null);
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"Error cargando cargos: {ex}");
            ErrorMessage = "No fue posible cargar los cargos.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error inesperado cargando cargos: {ex}");
            ErrorMessage = "Ocurrió un error al consultar los cargos.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadChargesByRoleAsync(UserType role, int? selectedChargeId)
    {
        bool indiEsta = role == UserType.Dire;
        string url = $"api/charges/combo/{indiEsta.ToString().ToLowerInvariant()}";

        var chargesResponse =
            await _repository.GetAsync<ObservableCollection<Charge>>(url);

        Charges = chargesResponse ?? new ObservableCollection<Charge>();
        FilteredCharges = new ObservableCollection<Charge>(Charges);

        SelectedCharge = selectedChargeId.HasValue
            ? Charges.FirstOrDefault(x => x.Id == selectedChargeId.Value)
            : null;

        ChargeDisplay = SelectedCharge?.Name ?? "Seleccione un cargo";
    }

    private void ClearCharges()
    {
        Charges.Clear();
        FilteredCharges.Clear();
        SelectedCharge = null;
        ChargeDisplay = "Seleccione un cargo";
        ChargeFilter = string.Empty;
        IsChargeListVisible = false;
    }
    private void ClearDirectGroups()
    {
        DirectGroups.Clear();
        FilteredDirectGroups.Clear();
        SelectedDirectGroup = null;
        DirectGroupDisplay = "Seleccione un grupo directo";
        DirectGroupFilter = string.Empty;
        IsDirectGroupListVisible = false;
    }


    [RelayCommand]
    private void ClearCharge()
    {
        SelectedCharge = null;
        ClearDirectGroups();
    }

    [RelayCommand]
    private void ClearDirectGroup()
    {
        SelectedDirectGroup = null;
        DirectGroupDisplay = "Seleccione un grupo directo";
        DirectGroupFilter = string.Empty;
        IsDirectGroupListVisible = false;
    }

    [RelayCommand]
    private void ClearRole()
    {
        SelectedRole = null;
    }

    [RelayCommand]
    private async Task SelectImageAsync()
    {
        try
        {
            var images = await MediaPicker.Default.PickPhotosAsync();
            var image = images.FirstOrDefault();

            if (image is not null)
                await ProcessImageAsync(image);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "No fue posible seleccionar la fotografía.";
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        try
        {
            var permission = await Permissions.CheckStatusAsync<Permissions.Camera>();

            if (permission != PermissionStatus.Granted)
                permission = await Permissions.RequestAsync<Permissions.Camera>();

            if (permission != PermissionStatus.Granted)
            {
                ErrorMessage = "No se concedió el permiso de cámara.";
                return;
            }

            if (!MediaPicker.Default.IsCaptureSupported)
            {
                ErrorMessage = "El dispositivo no admite captura de fotografías.";
                return;
            }

            var image = await MediaPicker.Default.CapturePhotoAsync();

            if (image is not null)
                await ProcessImageAsync(image);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            ErrorMessage = "No fue posible abrir la cámara.";
        }
    }

    private async Task ProcessImageAsync(FileResult image)
    {
        using var stream = await image.OpenReadAsync();
        using var memoryStream = new MemoryStream();

        await stream.CopyToAsync(memoryStream);

        User.Photo = Convert.ToBase64String(memoryStream.ToArray());
        ImageUrl = image.FullPath;

        OnPropertyChanged(nameof(User));
        LoadProfileImage();
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(User.FirstName))
        {
            ErrorMessage = "Ingrese los nombres.";
            return;
        }

        if (string.IsNullOrWhiteSpace(User.LastName))
        {
            ErrorMessage = "Ingrese los apellidos.";
            return;
        }

        if (SelectedCountry is null)
        {
            ErrorMessage = "Seleccione un país.";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            if (SelectedRole is not null)
                User.UserType = SelectedRole.Value;

            User.CountryId = SelectedCountry.Id;
            User.ChargeId = SelectedCharge?.Id;
            User.DirectGroupId = IsDirectorRole ? SelectedDirectGroup?.Id : null;

            var rememberMe = await _tokenService.GetRememberMeAsync();

            var response = await _authenticationService.UpdateProfileAsync(
                User,
                rememberMe);

            if (response is null)
            {
                ErrorMessage = "No fue posible actualizar el perfil.";
                return;
            }

            await Shell.Current.DisplayAlertAsync("Mi perfil", "Los datos se actualizaron correctamente.", "Aceptar");

            if (Shell.Current is AppShell appShell)
                await appShell.RefreshFlyoutHeaderAsync();
        }
        catch (HttpRequestException ex)
        {
            Debug.WriteLine($"Error actualizando perfil: {ex}");
            ErrorMessage = "No fue posible actualizar los datos.";
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error inesperado: {ex}");
            ErrorMessage = "Ocurrió un error al guardar el perfil.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void FilterRoles()
    {
        FilteredRoles = new ObservableCollection<UserTypeOption>(
            Roles.Where(x =>
                string.IsNullOrWhiteSpace(RoleFilter) ||
                x.DisplayName.Contains(RoleFilter, StringComparison.OrdinalIgnoreCase)));
    }

    private void FilterCountries()
    {
        FilteredCountries = new ObservableCollection<Country>(
            Countries.Where(x =>
                !string.IsNullOrWhiteSpace(x.Name) &&
                x.Name.Contains(CountryFilter, StringComparison.OrdinalIgnoreCase)));
    }

    private void FilterCharges()
    {
        FilteredCharges = new ObservableCollection<Charge>(
            Charges.Where(x =>
                !string.IsNullOrWhiteSpace(x.Name) &&
                x.Name.Contains(ChargeFilter, StringComparison.OrdinalIgnoreCase)));
    }

    private void FilterDirectGroups()
    {
        FilteredDirectGroups = new ObservableCollection<DirectGroup>(
            DirectGroups.Where(x =>
                !string.IsNullOrWhiteSpace(x.Name) &&
                x.Name.Contains(DirectGroupFilter, StringComparison.OrdinalIgnoreCase)));
    }

    [RelayCommand]
    private void ToggleRoleList()
    {
        IsRoleListVisible = !IsRoleListVisible;
        IsCountryListVisible = false;
        IsChargeListVisible = false;
        IsDirectGroupListVisible = false;
    }

    [RelayCommand]
    private void ToggleCountryList()
    {
        IsCountryListVisible = !IsCountryListVisible;
        IsRoleListVisible = false;
        IsChargeListVisible = false;
        IsDirectGroupListVisible = false;
    }

    [RelayCommand]
    private void ToggleChargeList()
    {
        IsChargeListVisible = !IsChargeListVisible;
        IsRoleListVisible = false;
        IsCountryListVisible = false;
        IsDirectGroupListVisible = false;
    }

    [RelayCommand]
    private void ToggleDirectGroupList()
    {
        IsDirectGroupListVisible = !IsDirectGroupListVisible;
        IsRoleListVisible = false;
        IsCountryListVisible = false;
        IsChargeListVisible = false;
    }

    private void LoadProfileImage()
    {
        if (string.IsNullOrWhiteSpace(User?.Photo))
        {
            ProfileImage = null;
            return;
        }

        try
        {
            var imageBytes = Convert.FromBase64String(User.Photo);
            ProfileImage = ImageSource.FromStream(() => new MemoryStream(imageBytes));
        }
        catch (FormatException ex)
        {
            Debug.WriteLine($"Error convirtiendo fotografía: {ex}");
            ProfileImage = null;
        }
    }
}