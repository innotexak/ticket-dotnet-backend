using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeiTicke.TicketManagement.Domain.Entities;
using TeiTicket.TicketManagement.Domain.Entities;

namespace TeiTicket.TicketManagement.Persistence.Configurations
{
    public class AuthenticationConfiguration : IEntityTypeConfiguration<Authentication>
    {
        public void Configure(EntityTypeBuilder<Authentication> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AccessToken).IsRequired();
            builder.Property(a => a.RefreshToken).IsRequired();

            // Optional: One-to-One relationship with User
            builder.HasOne<User>()
                   .WithMany()
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
