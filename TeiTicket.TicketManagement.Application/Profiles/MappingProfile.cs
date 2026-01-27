using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesList;
using TeiTicket.TicketManagement.Application.Features.Categories.Queries.GetCategoriesListWithEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.CreateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.DeleteEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Commands.UpdateEvent;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventDetail;
using TeiTicket.TicketManagement.Application.Features.Events.Queries.GetEventList;


namespace TeiTicket.TicketManagement.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() { 
            CreateMap<Event, EventListVm>().ReverseMap();
            CreateMap<Event, EventDetailVm>().ReverseMap();
            CreateMap<Category, CategoryDto>();
            CreateMap<Category, CategoriesListVm>();
            CreateMap<Category, CategoryEventListVm>();
            CreateMap<Event, CreateEventCommand>().ReverseMap();
            CreateMap<Event, UpdateEventCommand>().ReverseMap();
            //CreateMap<Event, DeleteEventCommand>();


        }    
    }
}
