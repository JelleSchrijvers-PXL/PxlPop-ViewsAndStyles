using PxlPop.App.Pages;

namespace PxlPop.App
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(SettingsPage));
        }
        private async void Favourites_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(FavouritesPage));
        }   
        private async void Info_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(InfoPage));
        }
        private async void LineUp_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(LineupPage));
        }
        private async void Order_CLicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(TicketPage));
        }
    }
}
