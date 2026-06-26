using Bixer.Mobile.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Bixer.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

       
        private string BaseUrl => DeviceInfo.Platform == DevicePlatform.Android
                ? "http://172.20.10.3:7019/api/Users/"
                : "http://localhost:7019/api/Users/";

        
        private string SavedJobsUrl => DeviceInfo.Platform == DevicePlatform.Android
                ? "http://110.220.11.252:7019/api/SavedJobs/"
                : "http://localhost:7019/api/SavedJobs/";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<User?> Register(User user)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}register", user);
            if (response.IsSuccessStatusCode) return await response.Content.ReadFromJsonAsync<User>();
            return null;
        }

        public async Task<User?> Login(string email, string password)
        {
            var loginData = new User { Email = email, Password = password };
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}login", loginData);
            if (response.IsSuccessStatusCode) return await response.Content.ReadFromJsonAsync<User>();
            return null;
        }

        public async Task<bool> UpdateProfile(User updatedUser)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}update", updatedUser);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
        public async Task<bool> IsEmailTaken(string email)
        {
            try
            {
                // Aceasta va verifica dacă email-ul există deja folosind endpoint-ul de register
                
                var response = await _httpClient.GetAsync($"{BaseUrl}check-email?email={email}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return bool.Parse(content);
                }
                return false;
            }
            catch { return false; }
        }

        public async Task<List<AdzunaJob>> GetJobsAsync(string query, string country = "gb")
        {
            try
            {
                string appId = "2d5d0dc0";
                string appKey = "ec292482e34f00d756aa0acb9d0160a5";
                string encodedQuery = Uri.EscapeDataString(query);

               
                var url = $"https://api.adzuna.com/v1/api/jobs/{country}/search/1?app_id={appId}&app_key={appKey}&results_per_page=20&what={encodedQuery}";

                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    var content = Encoding.UTF8.GetString(bytes);

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = System.Text.Json.JsonSerializer.Deserialize<AdzunaResponse>(content, options);

                    return result?.Results ?? new List<AdzunaJob>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"EROARE API ADZUNA ({country}): {ex.Message}");
            }
            return new List<AdzunaJob>();
        }

        

        public async Task<bool> SaveJobAsync(SavedJob savedJob)
        {
            try
            {
               
                var json = System.Text.Json.JsonSerializer.Serialize(savedJob);
                System.Diagnostics.Debug.WriteLine($"TRIMIT LA API: {json}");

                var response = await _httpClient.PostAsJsonAsync(SavedJobsUrl, savedJob);

                System.Diagnostics.Debug.WriteLine($"STATUS SALVARE: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Eroare cruntă la Like: {ex.Message}");
                return false;
            }
        }

        public async Task<List<SavedJob>> GetSavedJobsAsync(string email)
        {
            try
            {
                
                var url = $"{SavedJobsUrl}{Uri.EscapeDataString(email)}";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<SavedJob>>(content) ?? new List<SavedJob>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Eroare la încărcare favorite: {ex.Message}");
            }
            return new List<SavedJob>();
        }

        public async Task<bool> DeleteSavedJobAsync(string jobTitle)
        {
            try
            {
                var email = UserSession.CurrentUser?.Email;
                if (string.IsNullOrEmpty(email)) return false;

                
                var url = $"{SavedJobsUrl}delete?email={Uri.EscapeDataString(email)}&title={Uri.EscapeDataString(jobTitle)}";

                var response = await _httpClient.DeleteAsync(url);
                Debug.WriteLine($"Delete Status: {response.StatusCode}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Delete Exception: {ex.Message}");
                return false;
            }
        }

       

        public class AdzunaResponse
        {
            [JsonPropertyName("results")]
            public List<AdzunaJob> Results { get; set; }
        }

        public class AdzunaJob
        {
            [JsonPropertyName("id")]
            public string Id { get; set; }

            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("company")]
            public AdzunaCompany Company { get; set; }

            [JsonPropertyName("redirect_url")]
            public string RedirectUrl { get; set; }

            [JsonPropertyName("description")]
            public string Description { get; set; }

            // --- CÂMPURI NOI PENTRU PARTEA ECONOMICĂ ---
            [JsonPropertyName("salary_min")]
            public double? SalaryMin { get; set; }

            [JsonPropertyName("salary_max")]
            public double? SalaryMax { get; set; }

            [JsonPropertyName("location")]
            public AdzunaLocation Location { get; set; }

            

            public string CompanyName => Company?.Display_Name ?? "Firmă Necunoscută";
            public string City => Location?.Display_Name ?? "Oraș Necunoscut";

            public string DisplaySalary => SalaryMin.HasValue
                ? $"{SalaryMin.Value:N0} - {SalaryMax.Value:N0} pe an"
                : "Salariu nespecificat";
        }

        public class AdzunaCompany
        {
            [JsonPropertyName("display_name")]
            public string Display_Name { get; set; }
        }

        public class AdzunaLocation
        {
            [JsonPropertyName("display_name")]
            public string Display_Name { get; set; }
        }
    }
}