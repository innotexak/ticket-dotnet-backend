namespace TeiTicket.TicketManagement.Application.Common.Models
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int Limit { get; set; }
        public int Offset { get; set; }

        public bool HasNext => Offset + Limit < TotalCount;
        public bool HasPrevious => Offset > 0;
    }
}
