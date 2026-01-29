using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TeiTicke.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Persistence.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
 
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.Property(e=>e.Name)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
