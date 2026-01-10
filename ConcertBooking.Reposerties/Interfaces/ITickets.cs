using ConcertBooking.Entities;

namespace ConcertBooking.Reposerties.Interfaces
{
    public interface ITickets
    {
        Task<IEnumerable<int>> GetBookTicket(int id ); 
    }
}
