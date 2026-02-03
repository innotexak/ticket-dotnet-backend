using AutoMapper;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.CreateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.DeleteCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.UpdateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.UpdateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Queries;


namespace TeiTicket.TicketManagement.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() { 
            CreateMap<Event, EventListVm>().ReverseMap();
            CreateMap<Event, EventDetailVm>().ReverseMap();
            CreateMap<Event, CreateEventCommand>().ReverseMap();
            CreateMap<Event, UpdateEventCommand>().ReverseMap();

            CreateMap<Category, CreateCategoryDto>();
            CreateMap<Category, CategoriesListVm>();
            CreateMap<Category, CategoryEventListVm>();
            CreateMap<Category, DeleteCategoryCommand>();
            CreateMap<Category, UpdateCategoryCommand>().ReverseMap();

            CreateMap<Order, OrderListVm>();
            CreateMap<Order, CreateOrderCommand>().ReverseMap();
            CreateMap<Order, UpdateOrderCommand>().ReverseMap();
           
        }    
    }
}
