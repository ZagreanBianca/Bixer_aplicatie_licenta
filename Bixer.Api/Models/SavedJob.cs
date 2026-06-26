using System.ComponentModel.DataAnnotations;

namespace Bixer.Api.Models
{
    public class SavedJob
    {
        [Key] 
        public int Id { get; set; }
        public string UserEmail { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string RedirectUrl { get; set; }
    }
}
