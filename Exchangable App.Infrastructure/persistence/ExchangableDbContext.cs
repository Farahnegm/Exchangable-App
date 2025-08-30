using Exchangable_App.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Exchangable_App.Infrastructure.Persistence
{
    public class ExchangabLeDbContext : IdentityDbContext<User>
    {
        public ExchangabLeDbContext(DbContextOptions<ExchangabLeDbContext> options)
            : base(options) 
        {
        }
        
        public DbSet<Item> Items { get; set; }
        public DbSet<TradeRequest> TradeRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User → Items
            modelBuilder.Entity<User>()
                .HasMany(u => u.Items)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade); 

            // TradeRequest → FromUser
            modelBuilder.Entity<TradeRequest>()
                .HasOne(tr => tr.FromUser)
                .WithMany()
                .HasForeignKey(tr => tr.FromUserId)
                .OnDelete(DeleteBehavior.Restrict); 

            // TradeRequest → ToUser
            modelBuilder.Entity<TradeRequest>()
                .HasOne(tr => tr.ToUser)
                .WithMany()
                .HasForeignKey(tr => tr.ToUserId)
                .OnDelete(DeleteBehavior.Restrict); 

            // TradeRequest → OfferedItem
            modelBuilder.Entity<TradeRequest>()
                .HasOne(tr => tr.OfferedItem)
                .WithMany()
                .HasForeignKey(tr => tr.OfferedItemId)
                .OnDelete(DeleteBehavior.Restrict); 

            // TradeRequest → RequestedItem
            modelBuilder.Entity<TradeRequest>()
                .HasOne(tr => tr.RequestedItem)
                .WithMany()
                .HasForeignKey(tr => tr.RequestedItemId)
                .OnDelete(DeleteBehavior.Restrict); 
        }

    }
}
