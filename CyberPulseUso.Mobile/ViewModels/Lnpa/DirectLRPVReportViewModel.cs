using CyberPulseUso.Mobile.Services.Interfaces;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CyberPulseUso.Mobile.ViewModels.Lnpa;

public class DirectLRPVReportViewModel : INotifyPropertyChanged
{
    private readonly IApiRepository _apiRepository;
    private const string _reportUrl =
        "api/directlrpvs/pdf/pivot";
    private bool _isBusy;
    public bool CanGenerate => !IsBusy;
    private string _errorMessage = string.Empty;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (_isBusy == value) return;

            _isBusy = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanGenerate));
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage == value) return;
            _errorMessage = value;
            OnPropertyChanged();
        }
    }
    public DirectLRPVReportViewModel(IApiRepository apiRepository)
    {
        _apiRepository = apiRepository;
    }

    public async Task<byte[]?> GenerateReportAsync()
    {
        if (IsBusy)
            return null;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            return await _apiRepository.GetFileAsync(_reportUrl);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}