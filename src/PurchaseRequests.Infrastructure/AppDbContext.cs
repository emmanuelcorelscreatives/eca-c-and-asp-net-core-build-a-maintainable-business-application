using Microsoft.EntityFrameworkCore;
using PurchaseRequests.Domain;
namespace PurchaseRequests.Infrastructure;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<PurchaseRequest> Requests => Set<PurchaseRequest>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var r = model.Entity<PurchaseRequest>();
        r.HasKey(x => x.Id); r.Property(x => x.Version).IsConcurrencyToken();
        r.Property(x => x.Title).HasMaxLength(200).IsRequired();
        r.Property(x => x.RequesterId).IsRequired(); r.Property(x => x.Status).IsRequired();
        r.Ignore(x => x.Total);
        r.HasMany(x => x.Lines).WithOne().HasForeignKey("RequestId").OnDelete(DeleteBehavior.Cascade);
        r.Navigation(x => x.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
        r.HasMany(x => x.History).WithOne().HasForeignKey("RequestId").OnDelete(DeleteBehavior.Cascade);
        r.Navigation(x => x.History).UsePropertyAccessMode(PropertyAccessMode.Field);
        model.Entity<PurchaseLine>().Ignore(x => x.Amount);
    }
    public Task<PurchaseRequest?> Load(Guid id) => Requests.Include(x => x.Lines).Include(x => x.History).SingleOrDefaultAsync(x => x.Id == id);
}
