using ConcertBooking.Entities;
using ConcertBooking.Reposerties.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.Reposerties.Services
{
    public class ConcertRepo : IConcertRepo
    {
        private  readonly ApplicationDbContext _context;

        public ConcertRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task Edit(Concert concert)
        {
            _context.Concerts.Update(concert);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Concert>> GetAll()
        {
            return await _context.Concerts.Include(artist => artist.Artist).Include(Venue => Venue.Venue).ToListAsync();

        }

        public async Task<Concert> GetById(int id)
        {
            return await _context.Concerts.Include(artist => artist.Artist).Include(venue => venue.Venue).FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task Delete(Concert concert)
        {
            _context.Concerts.Remove(concert);
            await _context.SaveChangesAsync();
        }

        public async Task Save(Concert concert)
        {
            await _context.Concerts.AddAsync(concert);
            await _context.SaveChangesAsync();
        }
    }
}
