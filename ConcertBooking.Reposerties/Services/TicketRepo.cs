using ConcertBooking.Reposerties.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConcertBooking.Reposerties.Services
{
    public class TicketRepo : ITickets
    {
        private readonly ApplicationDbContext _context;

        public TicketRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<int>> GetBookTicket(int id)
        {
            var bookTicket = await _context.Tickets.Where(t => t.ConcertId == id && t.IsBooked)
                            .Select(t => t.SeatNumber).ToListAsync();

            return bookTicket;
        }
    }
}
