namespace PxlPop.App.Pages;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

    private void ContentPage_Appearing(object sender, EventArgs e)
    {
        DarkModeSwitch.IsToggled =
            Application.Current.UserAppTheme == AppTheme.Dark;

        DarkModeLabel.Text = DarkModeSwitch.IsToggled
            ? "Darkmode aan"
            : "Darkmode uit";
    }
    private void DarkModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Application.Current.UserAppTheme =
            e.Value ? AppTheme.Dark : AppTheme.Light;

        DarkModeLabel.Text = e.Value
            ? "Darkmode aan"
            : "Darkmode uit";
    }
}