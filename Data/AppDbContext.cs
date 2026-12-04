using Microsoft.EntityFrameworkCore;
using foodies_api.Models.Entities;

namespace foodies_api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<UserLikeBusiness> UserLikeBusinesses { get; set; }
    public DbSet<Review> Reviews { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>()
            .HasKey(user => user.Id);

        builder.Entity<Business>()
            .HasKey(business => business.Id);

        builder.Entity<Review>()
            .HasKey(review => review.Id);

        builder.Entity<Review>()
            .HasOne(review => review.User) 
            .WithMany(user => user.Reviews)
            .HasForeignKey(review => review.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserLikeBusiness>().HasKey(ub => new { ub.UserId, ub.BusinessId });

        builder.Entity<UserLikeBusiness>()
            .HasOne<Business>(ub => ub.Business)
            .WithMany(u => u.UserLikeBusinesses);

        builder.Entity<UserLikeBusiness>()
            .HasOne<User>(ub => ub.User)
            .WithMany(u => u.UserLikeBusinesses);
    }

    /// <summary>
    /// Creates a new <see cref="AppDbContext"/> instance using the 
    /// provided configuration to build the connection string.
    /// </summary>
    /// <param name="config">The application configuration containing the "DbPassword" key.</param>
    /// <returns>A configured <see cref="AppDbContext"/> instance.</returns>
    public static AppDbContext Create(IConfiguration config)
    {
        var dbPassword = config["DbPassword"];
        var conn =
            $"User Id=postgres;Host=foodies-api-db;Port=5432;Database=foodiesapidb;Password={dbPassword};Pooling=true;";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(conn);

        return new AppDbContext(optionsBuilder.Options);
    }
}
