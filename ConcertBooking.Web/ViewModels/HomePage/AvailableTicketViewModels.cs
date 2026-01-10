namespace ConcertBooking.Web.ViewModels.HomePage
{
    public class AvailableTicketViewModels
    {
        public int ConcertId { get; set; }
        public string? ConcertName { get; set; }
        public string? ConcertImage { get; set; }
        public string? Description { get; set; }
        public List<int> AvailabeSeats { get; set; }
    }
}
