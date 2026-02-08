using System.ComponentModel.DataAnnotations;

namespace JobMarketApp.Models
{
    public class Technology
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public List<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
    }
}
