using System.Collections.Generic;

namespace JobMarketApp.Models
{
    public class DashboardViewModel
    {
        public int CompaniesCount { get; set; }
        public int JobOffersCount { get; set; }
        public int TechnologiesCount { get; set; }
        public List<JobOffer> LatestOffers { get; set; }
        public Dictionary<string, int> LevelDistribution { get; set; }

    }
}
