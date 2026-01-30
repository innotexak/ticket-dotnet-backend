using CsvHelper;
using System.Globalization;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport;

namespace TeiTicket.TicketManagement.Infrastructure.FileExport
{
    public class CsvExporter : ICsvExporter
    {
        public byte[] ExportToCsv(List<EventExportDto> eventExportDtos)
        {
            using var memoryStream = new MemoryStream();
            using (var streamWriter = new StreamWriter(memoryStream))
            {
                using var csWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);
                csWriter.WriteRecords(eventExportDtos);
            }
            return memoryStream.ToArray();
        }
    }
}
