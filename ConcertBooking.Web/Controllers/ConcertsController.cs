using ConcertBooking.Entities;
using ConcertBooking.Reposerties.Interfaces;
using ConcertBooking.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConcertBooking.Web.Controllers
{

    public class ConcertsController : Controller
    {
        private readonly IConcertRepo? _concertRepo;
        private readonly IVenueRepo? _venueRepo;
        private readonly IArtistRepo? _artistRepo;
        private readonly IUtilityRepo? _utilityRepo;

        private string containerName = "ConcertImage";

        public ConcertsController(IArtistRepo artistRepo, IUtilityRepo? utilityRepo, IConcertRepo? concertRepo, IVenueRepo? venueRepo)
        {            
            _utilityRepo = utilityRepo;
            _concertRepo = concertRepo;
            _venueRepo = venueRepo;
           _artistRepo= artistRepo;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<ConcertViewModel> vm = new List<ConcertViewModel>();

            var concerts = await _concertRepo.GetAll();
            foreach (var concert in concerts)
            {
                vm.Add(new ConcertViewModel
                {
                    Id = concert.Id,
                    Name = concert.Name,
                    DateTime = concert.DateTime,
                    ArtistName = concert.Artist.Name,
                    VenueName = concert.Venue.Name,
                });
            }
            return View(vm);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var venueList = await _venueRepo.GetAll();
            var artistList = await _artistRepo.GetAll();

            ViewBag.Venue = new SelectList(venueList, "Id", "Name");
            ViewBag.Artist = new SelectList(artistList, "Id", "Name");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateConcertViewModel vm)
        {
            var concert = new Concert
            {
                Name = vm.Name,
                Description = vm.Description,
                DateTime = vm.DateTime,
                VenueId = vm.VenueId,
                ArtistId = vm.ArtistId
            };

            if (vm.ImageUrl != null)
            {
                concert.ImageUrl = await _utilityRepo.SaveImage(containerName, vm.ImageUrl);
            }
            await _concertRepo.Save(concert);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var concert = await _concertRepo.GetById(id);
            var venueList = await _venueRepo.GetAll();
            var artistList = await _artistRepo.GetAll();

            ViewBag.Venue = new SelectList(venueList, "Id", "Name");
            ViewBag.Artist = new SelectList(artistList, "Id", "Name");
            EditConcertViewModel vm = new EditConcertViewModel
            {
                Id = concert.Id,
                Name = concert.Name,
                DateTime = concert.DateTime,
                ImageUrl = concert.ImageUrl,
                Description = concert.Description,
                ArtistId = concert.ArtistId,
                VenueId = concert.VenueId,
            };
            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(EditConcertViewModel vm)
        {

            var concert = await _concertRepo.GetById(vm.Id);
            concert.Name = vm.Name;
            concert.Description = vm.Description;
            concert.DateTime = vm.DateTime;
            concert.ArtistId = vm.ArtistId;
            concert.VenueId = vm.VenueId;

            if (vm.ChooseImage != null)
            {
                concert.ImageUrl = await _utilityRepo.EditImage(containerName, vm.ChooseImage, concert.ImageUrl);
            }
            else
            {
                concert.ImageUrl = vm.ImageUrl;
            }
            await _concertRepo.Edit(concert);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var concert = await _concertRepo.GetById(id);
            await _concertRepo.Delete(concert);
            return RedirectToAction("Index");
        }
    }
}
