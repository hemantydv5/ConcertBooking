using System.Diagnostics;
using System.Threading.Tasks;
using ConcertBooking.Reposerties.Interfaces;
using ConcertBooking.Web.Models;
using ConcertBooking.Web.ViewModels;
using ConcertBooking.Web.ViewModels.HomePage;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConcertRepo _concertRepo;
        public HomeController(IConcertRepo concertRepo)
        {
            _concertRepo = concertRepo;
        }

        public async Task<IActionResult> Index()
        {
            DateTime today = DateTime.Now;
            var concert = await _concertRepo.GetAll();
            var vm = concert.Select(o => new HomeConcertViewModel
            {
                ConcertId = o.Id,
                ConcertName = o.Name,
                ArtistName = o.Artist!.Name,
                ConcertImage = o.ImageUrl,
                Description = o.Description!.Length >= 100 ? o.Description.Substring(0, 100) : o.Description,
            }).ToList();
            return View(vm);
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var getData = await _concertRepo.GetById(id);
                if (getData is null)
                {
                    return NotFound();
                }
                var concertDetails = new HomeConcertDetailsViewModel
                {
                    ConcertId = getData.Id,
                    ConcertName = getData.Name,
                    Description = getData.Description,
                    ConcertDateTime = getData.DateTime,
                    ArtistName = getData.Artist!.Name,
                    ArtistImage = getData.ImageUrl,
                    VenueName = getData.Venue.Name,
                    VenueAddress = getData.Venue.Address,
                    ConcertImage = getData.ImageUrl,
                };


                return View(concertDetails);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
