namespace Bixer.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        var navPage = new NavigationPage(new MainPage());
        navPage.BarBackgroundColor = Color.FromArgb("#5F9EA0");

        Routing.RegisterRoute(nameof(FavoritesPage), typeof(FavoritesPage));
        // Înregistrăm ruta pentru HomePage
        Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
        
        Routing.RegisterRoute(nameof(SearchJobPage), typeof(SearchJobPage));
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        UserSession.CurrentUser = null;
        await Shell.Current.GoToAsync("//LoginPage");
    }
}