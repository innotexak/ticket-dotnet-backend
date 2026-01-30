using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport;

namespace TeiTicket.TicketManagement.Application.Contracts.Infrastructure
{
    public interface ICsvExporter
    {
        byte[] ExportToCsv(List<EventExportDto> eventExportDtos);
    }
}
