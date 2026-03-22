
using System.Diagnostics;
using ConcertBooking.Reposerties.Interfaces;
using ConcertBooking.Web.Models;
using ConcertBooking.Web.ViewModels.HomePage;
using Microsoft.AspNetCore.Mvc;

namespace ConcertBooking.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConcertRepo _concertRepo;
        private readonly ITickets _ticketRepo;
        public HomeController(IConcertRepo concertRepo, ITickets ticketRepo)
        {
            _concertRepo = concertRepo;
            _ticketRepo = ticketRepo;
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
                    ArtistImage = getData.Artist.ImageUrl,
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

        public async Task<IActionResult> AvailableTicket(int id)
        {
            var concert = await _concertRepo.GetById(id);
            if (concert == null)
            {
                return NotFound();
            }
            var allSeats = Enumerable.Range(1, concert.Venue.SeatCapacity).ToList();
            var bookedTickets = await _ticketRepo.GetBookTicket(id);
            var availableSeats = allSeats.Except(bookedTickets).ToList();
            var viewModel = new AvailableTicketViewModels
            {
                ConcertId = concert.Id,
                ConcertName = concert.Name,
                AvailabeSeats = availableSeats
            };
            return View(viewModel);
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
