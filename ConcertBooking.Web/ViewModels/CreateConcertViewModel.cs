using ConcertBooking.Entities;

namespace ConcertBooking.Web.ViewModels
{
    public class CreateConcertViewModel
    {


        public string? Name { get; set; }
        public string? Description { get; set; }
        public IFormFile ImageUrl { get; set; }
        public DateTime DateTime { get; set; }
       
    }
}
