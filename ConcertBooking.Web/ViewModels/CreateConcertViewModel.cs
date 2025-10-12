using ConcertBooking.Entities;
using NuGet.Protocol.Core.Types;

namespace ConcertBooking.Web.ViewModels
{
    public class CreateConcertViewModel
    {


        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile ImageUrl { get; set; }
        public DateTime DateTime { get; set; }
        public int VenueId { get; set; }
        public int ArtistId { get; set; }


    }
}
