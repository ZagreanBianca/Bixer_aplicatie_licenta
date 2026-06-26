using Bixer.Mobile.Models;
using Bixer.Mobile.Services;

namespace Bixer.Mobile;

public partial class FavoritesPage : ContentPage
{
    private readonly ApiService _apiService;

    public FavoritesPage()
    {
        InitializeComponent();
        _apiService = new ApiService();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadFavorites(); // Această metodă trebuie să apeleze _apiService.GetSavedJobsAsync
    }

    private async Task LoadFavorites()
    {
        // Presupunem că ai o metodă GetSavedJobsAsync în ApiService
        var favs = await _apiService.GetSavedJobsAsync(UserSession.CurrentUser?.Email);
        FavoritesListView.ItemsSource = favs;
    }

    private async void OnOpenJobClicked(object sender, EventArgs e)
    {
        try
        {
            var btn = (Button)sender;

            // Folosim 'dynamic' pentru a evita eroarea de transformare (Cast)
            // Aceasta va căuta proprietatea RedirectUrl indiferent de tipul obiectului
            dynamic job = btn.BindingContext;

            if (job != null && !string.IsNullOrEmpty(job.RedirectUrl))
            {
                // Deschide browser-ul implicit al telefonului/PC-ului
                await Launcher.OpenAsync(new Uri(job.RedirectUrl));
            }
            else
            {
                await DisplayAlert("Bixer", "Acest job nu are un link valid.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", "Nu am putut deschide link-ul: " + ex.Message, "OK");
        }
    }
    private async void OnDeleteJobClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        // Atenție: Verifică dacă tipul este 'Job' sau 'SavedJob' - ambele trebuie să meargă cu 'dynamic'
        dynamic job = btn.BindingContext;

        if (job == null) return;

        bool confirm = await DisplayAlert("Ștergere", $"Ștergem {job.Title}?", "Da", "No");

        if (confirm)
        {
            bool success = await _apiService.DeleteSavedJobAsync(job.Title);

            if (success)
            {
                await DisplayAlert("Succes", "Job șters!", "OK");
                await LoadFavorites(); // Reîncărcăm datele reale de pe server
            }
            else
            {
                await DisplayAlert("Eroare", "Serverul nu a putut șterge jobul. Încearcă din nou.", "OK");
            }
        }
    }
}