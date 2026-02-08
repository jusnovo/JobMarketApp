using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobMarketApp.Models
{
    public enum  JobLevel
    {
        Trainee, Junior, Mid, Senior, Lead, Head
    }
    public class JobOffer
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public JobLevel Level { get; set; }
        public string Description { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public DateTime DatePosted { get; set; }
        public int CompanyID { get; set; }
        public Company Company { get; set; }
        public List<Technology> Technologies { get; set; } = new List<Technology>();
    }
}
