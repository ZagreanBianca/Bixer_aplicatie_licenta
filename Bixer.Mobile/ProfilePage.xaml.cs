using Bixer.Mobile.Models;
using Bixer.Mobile.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Bixer.Mobile;

public partial class ProfilePage : ContentPage
{
    private readonly ApiService _apiService = new ApiService();
    private List<string> _allPossibleSkills = new List<string>
{
    // --- IT & Digital ---
    "Java", "JavaScript", "Python", "C#", "C++", "SQL", "React", "Angular", "Node.js",
    "Swift", "Kotlin", "PHP", "HTML/CSS", "Cybersecurity", "Cloud Computing (AWS/Azure)",
    "Data Analysis", "Power BI", "Tableau", "QA Testing", "UX/UI Design",

    // --- Vânzări & Marketing ---
    "Vânzări Directe", "Negociere", "CRM (Salesforce/HubSpot)", "Digital Marketing",
    "Social Media Management", "SEO/SEM", "Public Speaking", "Analiza Pieței",
    "Customer Service", "Telemarketing", "Copywriting", "Branding",

    // --- Management & Business ---
    "Project Management", "Agile/Scrum", "Leadership", "Planificare Strategică",
    "Managementul Timpului", "Bugetare", "HR", "Recrutare", "Training & Development",
    "Logistics", "Supply Chain", "ERP (SAP/Oracle)", "Risk Management",

    // --- Administrativ & Financiar ---
    "Contabilitate", "Facturare", "Microsoft Excel (Advanced)", "Pachet Office",
    "Secretariat", "Arhivare", "Analiză Financiară", "Audit", "Salarizare (Payroll)",

    // --- Horeca & Servicii ---
    "Management Hotelier", "Ospătărie", "Barman/Mixologie", "Bucătărie Internațională",
    "Siguranță Alimentară (HACCP)", "Event Planning", "Relații Clienți",

    // --- Tehnic & Industrial ---
    "Mentenanță Industrială", "Operare Utilaje CNC", "Electrician", "Instalator",
    "Sudură (MIG/TIG)", "Controlul Calității", "AutoCAD", "Citire Planuri Tehnice",

    // --- Soft Skills (Foarte căutate în orice anunț) ---
    "Lucru în echipă", "Comunicare asertivă", "Rezolvarea problemelor",
    "Adaptabilitate", "Gândire critică", "Inteligență emoțională",
    "Multitasking", "Orientare către rezultate", "Creativitate"
};

    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadCurrentUserData();
    }

    private void LoadCurrentUserData()
    {
        var user = UserSession.CurrentUser;
        if (user == null) return;

        // Date din API
        UserEmailLabel.Text = user.Email;
        WelcomeLabel.Text = user.FullName;
        NameEntry.Text = user.FullName;
        PhoneEntry.Text = user.Phone;
        EducationEntry.Text = user.Education;
        SkillsEntry.Text = user.Skills;
        DomainEntry.Text = user.Domain;
        if (LevelPicker.Items.Contains(user.Level)) LevelPicker.SelectedItem = user.Level;

        
        DescriptionEditor.Text = Preferences.Get("UserDescription", "");
        HighSchoolEntry.Text = Preferences.Get("UserHighSchool", "");
        BachelorEntry.Text = Preferences.Get("UserBachelor", "");
        MasterEntry.Text = Preferences.Get("UserMaster", "");
        CoursesEntry.Text = Preferences.Get("UserCourses", "");
        LanguagesEntry.Text = Preferences.Get("UserLanguages", "");
        HobbiesEntry.Text = Preferences.Get("UserHobbies", "");
        HasDriverLicenseCheck.IsChecked = Preferences.Get("UserHasLicense", false);
        LicenseCategoryEntry.Text = Preferences.Get("UserLicenseCat", "");
    }

    private void OnNameChanged(object sender, TextChangedEventArgs e) => UpdateHeaderInfo(e.NewTextValue);

    private void UpdateHeaderInfo(string name)
    {
        if (WelcomeLabel == null || InitialsLabel == null) return;
        WelcomeLabel.Text = string.IsNullOrWhiteSpace(name) ? "Utilizator Bixer" : name;
        if (string.IsNullOrWhiteSpace(name)) { InitialsLabel.Text = "?"; return; }
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        InitialsLabel.Text = parts.Length >= 2 ? $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper() : name[0].ToString().ToUpper();
    }

    private void OnSkillsTextChanged(object sender, TextChangedEventArgs e)
    {
        string lastPart = e.NewTextValue?.Split(',').Last().Trim().ToLower() ?? "";
        var filtered = _allPossibleSkills.Where(s => s.ToLower().Contains(lastPart)).ToList();
        SuggestionsListView.ItemsSource = filtered;
        SuggestionsFrame.IsVisible = filtered.Any() && !string.IsNullOrWhiteSpace(lastPart);
    }

    private void OnSkillSuggestedTapped(object sender, EventArgs e)
    {
        var selectedSkill = (sender as Label)?.Text;
        var parts = SkillsEntry.Text.Split(',').Select(p => p.Trim()).ToList();
        parts[parts.Count - 1] = selectedSkill;
        SkillsEntry.Text = string.Join(", ", parts) + ", ";
        SuggestionsFrame.IsVisible = false;
    }

    // --- Salvare Profil ---
    private async void OnSaveProfileClicked(object sender, EventArgs e)
    {
        if (UserSession.CurrentUser == null) return;

        if (ProfileCountryPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Atenție", "Vă rugăm selectați o țară!", "OK");
            return;
        }

        // SALVĂM TOTUL ÎN PREFERENCES 
        Preferences.Set("UserJobQuery", SkillsEntry.Text);
        string selectedText = ProfileCountryPicker.SelectedItem.ToString();
        string countryCode = selectedText.Substring(selectedText.Length - 3, 2);
        Preferences.Set("UserCountry", countryCode);

        // Salvăm noile câmpuri
        Preferences.Set("UserDescription", DescriptionEditor.Text);
        Preferences.Set("UserHighSchool", HighSchoolEntry.Text);
        Preferences.Set("UserBachelor", BachelorEntry.Text);
        Preferences.Set("UserMaster", MasterEntry.Text);
        Preferences.Set("UserCourses", CoursesEntry.Text);
        Preferences.Set("UserLanguages", LanguagesEntry.Text);
        Preferences.Set("UserHobbies", HobbiesEntry.Text);
        Preferences.Set("UserHasLicense", HasDriverLicenseCheck.IsChecked);
        Preferences.Set("UserLicenseCat", LicenseCategoryEntry.Text);

        // Actualizăm obiectul pentru API
        var user = UserSession.CurrentUser;
        user.FullName = NameEntry.Text;
        user.Phone = PhoneEntry.Text;
        user.Education = EducationEntry.Text;
        user.Skills = SkillsEntry.Text;
        user.Domain = DomainEntry.Text;
        user.Level = LevelPicker.SelectedItem?.ToString();

        var success = await _apiService.UpdateProfile(user);
        if (success)
        {
            await DisplayAlert("Succes", "Profil salvat!", "OK");

            
            await Task.Delay(300);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    
                    App.Current.MainPage = new NavigationPage(new SearchJobPage());
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Eroare critică navigare: {ex.Message}");
                }
            });
        }
    }

    private async void OnGenerateCVClicked(object sender, EventArgs e)
    {
        var user = UserSession.CurrentUser;
        if (user == null) return;

        QuestPDF.Settings.License = LicenseType.Community;
        try
        {
            string fileName = $"CV_{user.FullName.Replace(" ", "_")}.pdf";
            string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily(Fonts.Arial));

                    // --- HEADER: Nume și Contact ---
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text(user.FullName).FontSize(28).SemiBold().FontColor("#512BD4");
                            col.Item().Text($"{DomainEntry.Text} | {LevelPicker.SelectedItem?.ToString() ?? "Profesionist"}").FontSize(14).FontColor(QuestPDF.Helpers.Colors.Grey.Medium);
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().AlignRight().Text(user.Email);
                            col.Item().AlignRight().Text(PhoneEntry.Text);
                        });
                    });

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        // 1. DESPRE MINE
                        if (!string.IsNullOrWhiteSpace(DescriptionEditor.Text))
                        {
                            col.Item().PaddingTop(10).Text("PROFIL PERSONAL").FontSize(14).SemiBold().FontColor("#512BD4");
                            col.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");
                            col.Item().Text(DescriptionEditor.Text).Justify();
                        }

                        // 2. EDUCAȚIE (Toate subcategoriile)
                        col.Item().PaddingTop(20).Text("EDUCAȚIE ȘI FORMARE").FontSize(14).SemiBold().FontColor("#512BD4");
                        col.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");

                        if (!string.IsNullOrWhiteSpace(HighSchoolEntry.Text))
                            col.Item().PaddingTop(5).Text(x => { x.Span("Liceu: ").Bold(); x.Span(HighSchoolEntry.Text); });

                        if (!string.IsNullOrWhiteSpace(BachelorEntry.Text))
                            col.Item().PaddingTop(5).Text(x => { x.Span("Licență: ").Bold(); x.Span(BachelorEntry.Text); });

                        if (!string.IsNullOrWhiteSpace(MasterEntry.Text))
                            col.Item().PaddingTop(5).Text(x => { x.Span("Master: ").Bold(); x.Span(MasterEntry.Text); });

                        if (!string.IsNullOrWhiteSpace(CoursesEntry.Text))
                            col.Item().PaddingTop(5).Text(x => { x.Span("Cursuri/Certificări: ").Bold(); x.Span(CoursesEntry.Text); });

                        // 3. ABILITĂȚI (SKILLS)
                        col.Item().PaddingTop(20).Text("ABILITĂȚI TEHNICE (SKILLS)").FontSize(14).SemiBold().FontColor("#512BD4");
                        col.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");
                        col.Item().PaddingTop(5).Text(SkillsEntry.Text);

                        // 4. LIMBI STRĂINE ȘI HOBBY-URI (Pe două coloane)
                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("LIMBI STRĂINE").FontSize(14).SemiBold().FontColor("#512BD4");
                                c.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");
                                c.Item().PaddingTop(5).Text(string.IsNullOrWhiteSpace(LanguagesEntry.Text) ? "-" : LanguagesEntry.Text);
                            });
                            row.ConstantItem(20); // Spațiu între coloane
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("HOBBY-URI").FontSize(14).SemiBold().FontColor("#512BD4");
                                c.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");
                                c.Item().PaddingTop(5).Text(string.IsNullOrWhiteSpace(HobbiesEntry.Text) ? "-" : HobbiesEntry.Text);
                            });
                        });

                        // 5. INFORMAȚII SUPLIMENTARE (Permis)
                        if (HasDriverLicenseCheck.IsChecked)
                        {
                            col.Item().PaddingTop(20).Text("ALTE INFORMAȚII").FontSize(14).SemiBold().FontColor("#512BD4");
                            col.Item().PaddingBottom(5).LineHorizontal(1).LineColor("#512BD4");
                            col.Item().PaddingTop(5).Text($"Dețin permis de conducere, categoria: {LicenseCategoryEntry.Text}");
                        }
                    });

                    // Footer cu pagina
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generat prin ");
                        x.Span("Bixer App").SemiBold().FontColor("#512BD4");
                    });
                });
            }).GeneratePdf(filePath);

            await Launcher.Default.OpenAsync(new OpenFileRequest { File = new ReadOnlyFile(filePath) });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare PDF", "Închide PDF-ul vechi înainte de a genera unul nou! \n\nDetalii: " + ex.Message, "OK");
        }
    }
}