using AutoMapper;
using MediatR;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Contracts.Persistence;

namespace TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport
{
    public class GetEventsExportQueryHandlder : IRequestHandler<GetEventsExportQuery, EventExportFileVm>
    {
        private readonly IMapper _mapper;
        private readonly IAsyncRepository<Event> _eventRepository;
        private readonly ICsvExporter _csvExporter;

        public GetEventsExportQueryHandlder(IMapper mapper, IAsyncRepository<Event> eventRepository, ICsvExporter csvExporter)
        {
            _mapper = mapper;
            _eventRepository = eventRepository;
            _csvExporter = csvExporter;
        }
            public async Task<EventExportFileVm> Handle(GetEventsExportQuery request, CancellationToken cancellationToken)
            {
              var allEvents =  _mapper.Map<List<EventExportDto>>((await _eventRepository.ListAllAsync()).OrderBy(x=>x.Date));
                var fileData = _csvExporter.ExportToCsv(allEvents);

                var eventExportFileVm = new EventExportFileVm
                {
                    EventExportFileName = $"{Guid.NewGuid()}.csv",
                    ContentType = "text/csv",
                    Data = fileData
                };
                return eventExportFileVm;
            }
    }
}
