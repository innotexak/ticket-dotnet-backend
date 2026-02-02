using AutoMapper;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands;
using TeiTicket.TicketManagement.Application.Features.Orders.Queries;


namespace TeiTicket.TicketManagement.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() { 
            CreateMap<Event, EventListVm>().ReverseMap();
            CreateMap<Event, EventDetailVm>().ReverseMap();
            CreateMap<Category, CreateCategoryDto>();
            CreateMap<Category, CategoriesListVm>();
            CreateMap<Category, CategoryEventListVm>();
            CreateMap<Event, CreateEventCommand>().ReverseMap();
            CreateMap<Event, UpdateEventCommand>().ReverseMap();
            CreateMap<Order, OrderListVm>();
            CreateMap<Order, CreateOrderCommand>().ReverseMap();
        }    
    }
}
