using Bixer.Mobile.Services;
using Bixer.Mobile;

namespace Bixer.Mobile;

public partial class MainPage : ContentPage
{
    private readonly ApiService _apiService = new ApiService();

    public MainPage()
    {
        InitializeComponent();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Shell.Current != null)
        {
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
        }
    }
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(PasswordEntry.Text))
        {
            await DisplayAlert("Eroare", "Te rugăm să introduci email-ul și parola.", "OK");
            return;
        }

        try
        {
            var user = await _apiService.Login(EmailEntry.Text, PasswordEntry.Text);

            if (user != null)
            {
                UserSession.CurrentUser = user;

                await DisplayAlert("Succes", "Te-ai logat cu succes!", "OK");

                
                await Navigation.PushAsync(new HomePage());
            }
            else
            {
                await DisplayAlert("Eroare", "Email sau parolă incorectă.", "OK");
            }
        }
        catch (Exception ex)
        {
            // Debugger-ul Win32 apare adesea aici dacă API-ul nu răspunde
            await DisplayAlert("Eroare Rețea", "Nu s-a putut contacta serverul. Verifică dacă API-ul rulează.", "OK");
        }
    }


    private async void OnGoToRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}