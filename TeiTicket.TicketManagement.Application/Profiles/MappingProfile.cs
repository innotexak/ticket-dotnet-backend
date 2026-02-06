using AutoMapper;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ChangePassword;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.ForgotPassword;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Login;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.Register;
using TeiTicket.TicketManagement.Application.Features.Auth.Command.UpdateAccount;
using TeiTicket.TicketManagement.Application.Features.Auth.Queries.GetUserProfile;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.CreateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.DeleteCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Commands.UpdateCategory;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventExport;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.CreateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Commands.UpdateOrder;
using TeiTicket.TicketManagement.Application.Features.Orders.Queries;
using TeiTicket.TicketManagement.Domain.Entities;


namespace TeiTicket.TicketManagement.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() { 
            CreateMap<Event, EventListVm>().ReverseMap();
            CreateMap<Event, EventDetailVm>().ReverseMap();
            CreateMap<Event, CreateEventCommand>().ReverseMap();
            CreateMap<Event, UpdateEventCommand>().ReverseMap();
            CreateMap<Event, EventExportDto>();

            CreateMap<Category, CreateCategoryDto>();
            CreateMap<Category, CategoriesListVm>();
            CreateMap<Category, CategoryEventListVm>();
            CreateMap<Category, DeleteCategoryCommand>();
            CreateMap<Category, UpdateCategoryCommand>().ReverseMap();

            CreateMap<Order, OrderListVm>();
            CreateMap<Order, CreateOrderCommand>().ReverseMap();
            CreateMap<Order, UpdateOrderCommand>().ReverseMap();

            CreateMap<User, RegisterUserCommand>().ReverseMap();
            CreateMap<User, LoginCommand>().ReverseMap();
            CreateMap<User, UserProfileVm>();
            CreateMap<User, UpdateAccountCommand>().ReverseMap();
            CreateMap<User, ChangePasswordCommand>().ReverseMap();
            CreateMap<User, ForgotPasswordCommand>().ReverseMap();


        }    
    }
}
