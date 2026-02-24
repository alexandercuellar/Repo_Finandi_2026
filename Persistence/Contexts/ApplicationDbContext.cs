using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace Persistence.Contexts
{
    public class ApplicationDbContext:DbContext
    {
        private readonly IDateTimeService _dateTime;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDateTimeService dateTime) :base(options)
        {
            _dateTime = dateTime;
        }

        public DbSet<Region> Regions { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken= new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<AuditableBaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.Created = _dateTime.NowUTC;
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModified = _dateTime.NowUTC;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
