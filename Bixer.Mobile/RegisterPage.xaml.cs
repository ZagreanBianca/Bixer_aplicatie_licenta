using Bixer.Mobile.Models;
using Bixer.Mobile.Services;

namespace Bixer.Mobile;

public partial class RegisterPage : ContentPage
{
    private readonly ApiService _apiService = new ApiService();

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterConfirmClicked(object sender, EventArgs e)
    {
        string email = RegEmailEntry.Text?.Trim();
        string password = RegPasswordEntry.Text;
        string confirmPassword = ConfirmPasswordEntry.Text;

        
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            await DisplayAlert("Eroare", "Introduceți un email valid.", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Eroare", "Parolele nu coincid!", "OK");
            return;
        }

        //  VERIFICARE EMAIL EXISTENT
        bool isTaken = await _apiService.IsEmailTaken(email);

        if (isTaken)
        {
            await DisplayAlert("Eroare", "Acest email este deja asociat unui cont existent.", "OK");
            return;
        }

        // 3. Dacă totul e OK, procedăm la înregistrare
        var newUser = new User { Email = email, Password = password };
        var result = await _apiService.Register(newUser);

        if (result != null)
        {
            UserSession.CurrentUser = result;

            await DisplayAlert("Succes", "Cont creat! Te rugăm să îți completezi profilul pentru a vedea joburi relevante.", "OK");

            
            MainThread.BeginInvokeOnMainThread(() => {
                Application.Current.MainPage = new NavigationPage(new ProfilePage());
            });
        }
        else
        {
            await DisplayAlert("Eroare", "A apărut o problemă la server. Încercați mai târziu.", "OK");
        }
    }
}