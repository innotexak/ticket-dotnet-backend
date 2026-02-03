namespace TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport
{
    public class EventExportDto
    {
        public Guid EventId { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string ImageUrl { get; set; }
        public int Price { get; set; }
        public Guid CategoryId { get; set; }
    }
}