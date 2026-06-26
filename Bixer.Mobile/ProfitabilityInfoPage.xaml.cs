namespace Bixer.Mobile;

public partial class ProfitabilityInfoPage : ContentPage
{
    public ProfitabilityInfoPage()
    {
        InitializeComponent();
    }

    private async void OnGoToCalculatorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProfitabilityPage());
    }
}