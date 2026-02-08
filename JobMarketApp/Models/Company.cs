using System.ComponentModel.DataAnnotations;

namespace JobMarketApp.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<JobOffer> JobOffers { get; set; } = new();
    }
}
