using Microsoft.EntityFrameworkCore;

namespace PlanetCoreNative.DAL.ORM
{
    public partial class PlanetCoreNativeDbContext
    {
        public bool HasUnsavedChanges
        {
            get
            {
                ChangeTracker.DetectChanges();
                var result = ChangeTracker.Entries().Any(e =>
                    e.State == EntityState.Modified
                    || e.State == EntityState.Added
                    || e.State == EntityState.Deleted);
                return result;
            }
        }
    }
}
