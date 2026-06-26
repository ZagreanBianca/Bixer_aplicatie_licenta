using Bixer.Mobile.Models;
using Bixer.Mobile.Services;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Bixer.Mobile;

public partial class SearchJobPage : ContentPage
{
    private readonly ApiService _apiService;
    
    private ObservableCollection<ApiService.AdzunaJob> _jobsList = new ObservableCollection<ApiService.AdzunaJob>();
    private int _currentJobIndex = 0;

    public SearchJobPage()
    {
        InitializeComponent();
        _apiService = new ApiService();

        
        this.Loaded += (s, e) =>
        {
            _ = LoadJobs(); 
        };
    }

    private async Task LoadJobs()
    {
        var user = UserSession.CurrentUser;
        try
        {
            
            await Task.Delay(1000);

            
            string rawSkills = Preferences.Get("UserJobQuery", "Developer");
            string savedCountry = Preferences.Get("UserCountry", "gb");

           
            string cleanQuery = "Developer";
            if (!string.IsNullOrWhiteSpace(rawSkills))
            {
                cleanQuery = string.Join(" ", rawSkills.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries));
            }

            
            var results = await _apiService.GetJobsAsync(cleanQuery, savedCountry);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (results != null && results.Any())
                {
                    
                    _currentJobIndex = 0;

                    _jobsList.Clear();
                    foreach (var j in results) _jobsList.Add(j);

                    JobsCollection.ItemsSource = _jobsList;
                    JobsCollection.IsVisible = true;

                    
                    if (_jobsList.Count > 0)
                        JobsCollection.ScrollTo(0);

                    
                    SearchTitleLabel.Text = $"Joburi pentru: {rawSkills} în {savedCountry.ToUpper()}";
                }
                else
                {
                    SearchTitleLabel.Text = "Nu am găsit joburi pentru aceste criterii.";
                }
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Eroare LoadJobs: {ex.Message}");
        }
    }

    
    private async void OnLikeClicked(object sender, EventArgs e)
    {
        if (_jobsList == null || _jobsList.Count == 0) return;

        
        var currentJob = _jobsList[_currentJobIndex];

        var favoriteJob = new SavedJob
        {
            Title = currentJob.Title,
            CompanyName = currentJob.CompanyName,
            RedirectUrl = currentJob.RedirectUrl,
            UserEmail = UserSession.CurrentUser?.Email
        };

        await _apiService.SaveJobAsync(favoriteJob);
        MoveToNext();
    }

    public void OnRejectClicked(object sender, EventArgs e) => MoveToNext();

    private void MoveToNext()
    {
        MainThread.BeginInvokeOnMainThread(() => {
            if (_jobsList.Count > 0)
            {
                _currentJobIndex++; 

                if (_currentJobIndex < _jobsList.Count)
                {
                    
                    JobsCollection.ScrollTo(_currentJobIndex, position: ScrollToPosition.Start, animate: true);
                }
                else
                {
                    DisplayAlert("Bixer", "Ai parcurs toate joburile!", "OK");
                    _currentJobIndex = _jobsList.Count - 1; 
                }
            }
        });
    }

    public async void OnViewFavoritesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FavoritesPage());
    }
    public void OnHomeClicked(object sender, EventArgs e)
    {
        try
        {
            
            App.Current.MainPage = new NavigationPage(new HomePage());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Eroare navigare Home: {ex.Message}");
        }
    }
}