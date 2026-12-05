using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PaaPinden.Models;

namespace PaaPinden.Data
{
    public class PaaPindenContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<DiagramTool> DiagramTools { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Pind> Pinds { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Follow> Follows { get; set; }

        public PaaPindenContext(DbContextOptions<PaaPindenContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Pind>()
                .HasMany(p => p.Comments)
                .WithOne(c => c.Pind)
                .HasForeignKey(c => c.PindId)
                .IsRequired(false);

            builder.Entity<Pind>()
                .HasMany(p => p.LikedBy)
                .WithMany(u => u.LikedPinds)
                .UsingEntity(j => j.ToTable("PindLikes"));

            builder.Entity<Message>()
                .HasOne(m => m.Sender)
                 .WithMany(m => m.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Entity<Message>()
             .HasOne(m => m.Receiver)
             .WithMany(m => m.ReceivedMessages)
             .HasForeignKey(m => m.ReceiverId)
              .OnDelete(DeleteBehavior.NoAction);



            builder.Entity<Recipe>()
                .HasMany(r => r.Comments)
                .WithOne(c => c.Recipe)
                .HasForeignKey(c => c.RecipeId)
                .IsRequired(false);

            builder.Entity<Recipe>()
                .HasOne(r => r.ApplicationUser)
                .WithMany(a => a.Recipes)
                .HasForeignKey(r => r.ApplicationUserId)
                .IsRequired();

            builder.Entity<ApplicationUser>()
                .HasMany(a => a.Pinds)
                .WithOne(p => p.ApplicationUser)
                .HasForeignKey(p => p.ApplicationUserId)
                .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>()
                .HasMany(a => a.Comments)
                .WithOne(c => c.ApplicationUser)
                .HasForeignKey(c => c.ApplicationUserId);

            builder.Entity<Follow>()
                .HasOne(f => f.Follower)
                .WithMany(f => f.Following)
                .HasForeignKey(f => f.FollowerUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<Follow>()
                .HasOne(f => f.Following)
                .WithMany(f => f.Followers)
                .HasForeignKey(f => f.FollowingUserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<DiagramTool>()
                .HasMany(d => d.Projects)
                .WithOne(p => p.DiagramTool)
                .HasForeignKey(p => p.DiagramToolId)
                .IsRequired(false);

            builder.Entity<Project>()
                .HasOne(p => p.ApplicationUser)
                .WithMany(a => a.Projects)
                .HasForeignKey(p => p.ApplicationUserId)
                .IsRequired();
        }
    }
}
