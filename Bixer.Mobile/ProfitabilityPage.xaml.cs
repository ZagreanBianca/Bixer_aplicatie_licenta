using Bixer.Mobile.Models;
using Bixer.Mobile.Services; // Aici este AdzunaJob acum
using System.Collections.ObjectModel;
using System.Linq;
using static Bixer.Mobile.Services.ApiService; // Necesar pentru .Any() și .Average()

namespace Bixer.Mobile;

public partial class ProfitabilityPage : ContentPage
{     // În interiorul clasei ProfitabilityPage, definim baza de date de referință
    private readonly Dictionary<string, CountryMarketData> _marketReference = new Dictionary<string, CountryMarketData>
{
    { "ro", new CountryMarketData { MinRealisticAnual = 18000, MaxRealisticAnual = 40000, BaseMultiplier = 1.0 } },
    { "de", new CountryMarketData { MinRealisticAnual = 45000, MaxRealisticAnual = 80000, BaseMultiplier = 1.2 } },
    { "fr", new CountryMarketData { MinRealisticAnual = 35000, MaxRealisticAnual = 65000, BaseMultiplier = 1.1 } },
    { "gb", new CountryMarketData { MinRealisticAnual = 40000, MaxRealisticAnual = 85000, BaseMultiplier = 1.2 } },
    { "it", new CountryMarketData { MinRealisticAnual = 28000, MaxRealisticAnual = 50000, BaseMultiplier = 1.0 } },
    { "pl", new CountryMarketData { MinRealisticAnual = 20000, MaxRealisticAnual = 45000, BaseMultiplier = 0.9 } }
};
    private readonly ApiService _apiService = new ApiService();

    // Sursă de date pentru Tabelul din UI
    public ObservableCollection<ComparisonResult> AnalysisResults { get; set; } = new ObservableCollection<ComparisonResult>();

    // Configurare țări: Nume, Cod API, Cost Trai, Taxe estimate
    private readonly List<CountryProfile> _countries = new List<CountryProfile>
    {
        new CountryProfile { Name = "România", Code = "ro", MonthlyCost = 700, TaxPercentage = 0.42 },
        new CountryProfile { Name = "Germania", Code = "de", MonthlyCost = 1300, TaxPercentage = 0.38 },
        new CountryProfile { Name = "UK", Code = "gb", MonthlyCost = 1400, TaxPercentage = 0.25 },
        new CountryProfile { Name = "Franța", Code = "fr", MonthlyCost = 1250, TaxPercentage = 0.30 },
        new CountryProfile { Name = "Polonia", Code = "pl", MonthlyCost = 850, TaxPercentage = 0.35 },
        new CountryProfile { Name = "Olanda", Code = "nl", MonthlyCost = 1500, TaxPercentage = 0.37 },
        new CountryProfile { Name = "Italia", Code = "it", MonthlyCost = 1100, TaxPercentage = 0.33 },
        new CountryProfile { Name = "Spania", Code = "es", MonthlyCost = 1000, TaxPercentage = 0.30 },
        new CountryProfile { Name = "Austria", Code = "at", MonthlyCost = 1350, TaxPercentage = 0.35 }
    };

    public ProfitabilityPage()
    {
        InitializeComponent();
        BindingContext = this; // Permite UI-ului să vadă AnalysisResults
    }

    private async void OnAnalyzeAllClicked(object sender, EventArgs e)
    {
        string jobTitle = JobEntry.Text?.ToLower() ?? "";
        if (string.IsNullOrWhiteSpace(jobTitle)) { /* Alert... */ return; }

        AnalysisResults.Clear();
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;

        // Calculăm un multiplicator în funcție de skill
        double skillMultiplier = 1.0;
        if (jobTitle.Contains("java") || jobTitle.Contains("python") || jobTitle.Contains("senior")) skillMultiplier = 1.3;
        else if (jobTitle.Contains("php") || jobTitle.Contains("javascript")) skillMultiplier = 1.1;
        else if (jobTitle.Contains("junior") || jobTitle.Contains("intern")) skillMultiplier = 0.7;

        foreach (var country in _countries)
        {
            try
            {
                List<AdzunaJob> jobs = await _apiService.GetJobsAsync(jobTitle, country.Code);

                double avgMinAnualEuro = 0;
                if (jobs != null && jobs.Any(j => j.SalaryMin.HasValue))
                {
                    avgMinAnualEuro = ConvertToEuro(jobs.Average(j => j.SalaryMin.Value), country.Code);
                }

                // --- VALIDARE DINAMICĂ ---
                var reference = _marketReference.ContainsKey(country.Code) ? _marketReference[country.Code] : _marketReference["ro"];

                // Dacă API-ul e prea mic față de pragul țării SAU nu a găsit nimic
                if (avgMinAnualEuro < (reference.MinRealisticAnual * 0.5))
                {
                    // Aplicăm datele noastre de referință multiplicate cu "importanța" skill-ului
                    avgMinAnualEuro = reference.MinRealisticAnual * skillMultiplier;
                    // Calculăm un max proporțional
                    double avgMaxAnualEuro = reference.MaxRealisticAnual * skillMultiplier;

                    ProcessAndAddResult(country, avgMinAnualEuro, avgMaxAnualEuro);
                }
                else
                {
                    // Datele API sunt ok, le folosim
                    double avgMaxAnualEuro = ConvertToEuro(jobs.Average(j => j.SalaryMax ?? j.SalaryMin.Value), country.Code);
                    ProcessAndAddResult(country, avgMinAnualEuro, avgMaxAnualEuro);
                }
            }
            catch { /* Handle error */ }
        }
        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
    }

    // Metodă separată pentru a nu repeta codul de calcul net/index
    private void ProcessAndAddResult(CountryProfile country, double minAnual, double maxAnual)
    {
        double minBrutLunar = minAnual / 12;
        double maxBrutLunar = maxAnual / 12;
        double medieBrutLunar = (minBrutLunar + maxBrutLunar) / 2;

        double taxAmount = medieBrutLunar * country.TaxPercentage;
        double netLunar = medieBrutLunar - taxAmount;
        double profitIndex = ((netLunar - country.MonthlyCost) / netLunar) * 100;

        AnalysisResults.Add(new ComparisonResult
        {
            CountryName = country.Name,
            MinSalaryDisplay = $"{minBrutLunar:N0} €",
            MaxSalaryDisplay = $"{maxBrutLunar:N0} €",
            TaxInfo = $"{country.TaxPercentage * 100:F0}% ({taxAmount:N0} €)",
            CostOfLivingDetail = $"{country.MonthlyCost:N0} € (Chirie+Masă+Utilități)",
            MonthlyNetEuro = netLunar,
            ProfitIndex = profitIndex,
            StatusColor = profitIndex > 30 ? "#2ECC71" : (profitIndex > 10 ? "#F1C40F" : "#E74C3C")
        });
    }

    private double ConvertToEuro(double amount, string countryCode)
    {
        return countryCode switch
        {
            "gb" => amount * 1.17,
            "pl" => amount * 0.23,
            "ro" => amount * 0.20,
            _ => amount // Presupunem că restul sunt deja în Euro
        };
    }

    private List<AdzunaJob> GetMockDataForRomania(string title)
    {
        // Date simulate pentru România
        return new List<AdzunaJob> {
            new AdzunaJob { Title = title, SalaryMin = 25000, SalaryMax = 40000 }
        };
    }
    private void OnHomeClicked(object sender, EventArgs e)
    {
        try
        {
            // Resetăm navigarea către HomePage
            App.Current.MainPage = new NavigationPage(new HomePage());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Eroare navigare Home: {ex.Message}");
        }
    }
    public class CountryProfile
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public double MonthlyCost { get; set; }
        public double TaxPercentage { get; set; } // ex: 0.45 pentru 45%
    }

    public class ComparisonResult
    {
        public string CountryName { get; set; }
        public string MinSalaryDisplay { get; set; } // "50,000 €" sau "-"
        public string MaxSalaryDisplay { get; set; }
        public string TaxInfo { get; set; } // ex: "30% (1,200 €)"
        public string CostOfLivingDetail { get; set; } // ex: "1,200 € (Chirie, Utilități, Masă)"
        public double MonthlyNetEuro { get; set; }
        public double ProfitIndex { get; set; }
        public string StatusColor { get; set; }
    }
    public class CountryMarketData
    {
        public double MinRealisticAnual { get; set; }
        public double MaxRealisticAnual { get; set; }
        public double BaseMultiplier { get; set; } // Pentru a ajusta Java vs PHP de exemplu
    }


}
