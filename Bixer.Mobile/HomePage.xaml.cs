namespace Bixer.Mobile
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
            Title = "Acasă";
        }

        // Navigare către Search
        private async void OnGoToSearchClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SearchJobPage());
        }

        // Navigare către Profil 
        private async void OnGoToProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProfilePage());
        }

        // Logica de Logout
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Deconectare", "Sigur vrei să părăsești contul?", "Da", "Nu");
            if (confirm)
            {
                UserSession.CurrentUser = null;

                
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Application.Current.MainPage = new NavigationPage(new MainPage());
                });
            }
        }
        private async void OnProfitabilityClicked(object sender, EventArgs e)
        {
            
            await Navigation.PushAsync(new ProfitabilityInfoPage());
        }
    }
   }
