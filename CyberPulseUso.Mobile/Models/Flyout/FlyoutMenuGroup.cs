using System.Collections.ObjectModel;

namespace CyberPulseUso.Mobile.Models.Flyout;

public class FlyoutMenuGroup : ObservableCollection<FlyoutMenuEntry>
{
    public string Title { get; }

    public FlyoutMenuGroup(string title)
    {
        Title = title;
    }
}