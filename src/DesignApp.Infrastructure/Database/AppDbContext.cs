using DesignApp.Domain.Entities;
using DesignApp.Infrastructure.Ai;
using DesignApp.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DesignApp.Infrastructure.Database;

/// <summary>The EF Core database session for Postgres: the app's tables and ASP.NET Core Identity's accounts.</summary>
/// <param name="options">Connection and provider settings.</param>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    /// <summary>The rooms table.</summary>
    public DbSet<Room> Rooms => Set<Room>();

    /// <summary>The saved designs table.</summary>
    public DbSet<Design> Designs => Set<Design>();

    /// <summary>Floors of rooms.</summary>
    public DbSet<Floor> Floors => Set<Floor>();

    /// <summary>The rooms users build from scratch.</summary>
    public DbSet<RoomPlan> RoomPlans => Set<RoomPlan>();

    /// <summary>The photos of rooms to choose from.</summary>
    public DbSet<PhotoTake> PhotoTakes => Set<PhotoTake>();

    /// <summary>The products users shared from their photos.</summary>
    public DbSet<UploadedProduct> UploadedProducts => Set<UploadedProduct>();

    /// <summary>The likes and dislikes of public designs and rooms.</summary>
    public DbSet<GalleryVote> GalleryVotes => Set<GalleryVote>();

    /// <summary>The blog posts users marked as read.</summary>
    public DbSet<BlogRead> BlogReads => Set<BlogRead>();

    /// <summary>The likes and dislikes of blog posts.</summary>
    public DbSet<BlogVote> BlogVotes => Set<BlogVote>();

    /// <summary>The system log: exceptions the API caught for requests.</summary>
    public DbSet<SystemLog> SystemLogs => Set<SystemLog>();

    /// <summary>The one-row table of AI settings (see <see cref="Ai.AiSettings"/>).</summary>
    public DbSet<AiSettings> AiSettings => Set<AiSettings>();

    /// <summary>
    /// Adds Identity's tables, then applies every entity configuration in this assembly, such as
    /// <see cref="RoomConfiguration"/>.
    /// </summary>
    /// <param name="builder">Builds the database model.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasPostgresExtension(Constants.Persistence.TrigramExtension);
        // Identity names its tables like "AspNetUsers"; keep them snake_case like the rest.
        builder.Entity<AppUser>().ToTable(Constants.Persistence.Tables.Users);
        builder.Entity<IdentityRole>().ToTable(Constants.Persistence.Tables.Roles);
        builder.Entity<IdentityUserClaim<string>>().ToTable(Constants.Persistence.Tables.UserClaims);
        builder.Entity<IdentityUserLogin<string>>().ToTable(Constants.Persistence.Tables.UserLogins);
        builder.Entity<IdentityUserRole<string>>().ToTable(Constants.Persistence.Tables.UserRoles);
        builder.Entity<IdentityUserToken<string>>().ToTable(Constants.Persistence.Tables.UserTokens);
        builder.Entity<IdentityRoleClaim<string>>().ToTable(Constants.Persistence.Tables.RoleClaims);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
