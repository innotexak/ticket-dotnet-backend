using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeiTicket.TicketManagement.Application.Contracts.Infrastructure;
using TeiTicket.TicketManagement.Application.Models.Mail;
using TeiTicket.TicketManagement.Infrastructure.FileExport;
using TeiTicket.TicketManagement.Infrastructure.Mail;

namespace TeiTicket.TicketManagement.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastuctureServices(this IServiceCollection services, IConfiguration configuration) 
        {
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddTransient<IEmaileService, EmailService>();
            services.AddTransient<ICsvExporter, CsvExporter>();
            return services;
        }
        
    }
}
