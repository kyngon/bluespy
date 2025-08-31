using BluetoothObserver.Shared;
using Microsoft.EntityFrameworkCore;

namespace BluetoothObserver.Server.Data
{
    public class ObservationContext : DbContext
    {
        public ObservationContext(DbContextOptions<ObservationContext> options) : base(options) { }
        public DbSet<ObservationRecord> Observations { get; set; }
    }
}
