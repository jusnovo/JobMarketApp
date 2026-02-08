using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace JobMarketApp.Models
{
    public class FavouriteOffer
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public IdentityUser User { get; set; }
        public int JobOfferId { get; set; }
        public JobOffer JobOffer { get; set; }
    }
}
