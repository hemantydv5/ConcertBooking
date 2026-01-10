using System.ComponentModel.DataAnnotations;

namespace ConcertBooking.Entities
{
    public class Ticket
    {
        [Key]
        public int TicketId { get; set; }
        public int SeatNumber { get; set; }
        public bool IsBooked { get; set; }
        public int ConcertId { get; set; }
        public Concert Concert { get; set; }
        public int? BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}
