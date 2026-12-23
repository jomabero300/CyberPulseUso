namespace CyberPulseUso.Mobile.Models.Flyout;

public class FlyoutMenuEntry
{
    public string Title { get; set; } = string.Empty;

    public ImageSource? Icon { get; set; }

    public FlyoutItem ShellItem { get; set; } = null!;
}