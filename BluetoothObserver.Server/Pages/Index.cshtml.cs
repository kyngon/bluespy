using BluetoothObserver.Server.Data;
using BluetoothObserver.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BluetoothObserver.Server.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ObservationContext _context;
        public IndexModel(ObservationContext context)
        {
            _context = context;
        }

        public List<ObservationRecord> Observations { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ClientId { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? Manufacturer { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? DeviceId { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? MinRssi { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? From { get; set; }
        [BindProperty(SupportsGet = true)]
        public DateTime? To { get; set; }
        [BindProperty(SupportsGet = true)]
        public string SortBy { get; set; } = "Timestamp";
        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; } = "desc";
        [BindProperty(SupportsGet = true)]
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalPages { get; set; } = 1;

        public string? FromString => From?.ToString("yyyy-MM-ddTHH:mm");
        public string? ToString => To?.ToString("yyyy-MM-ddTHH:mm");

        public async Task OnGetAsync()
        {
            var query = _context.Observations.AsQueryable();
            if (!string.IsNullOrEmpty(ClientId))
                query = query.Where(o => o.ClientId == ClientId);
            if (!string.IsNullOrEmpty(Manufacturer))
                query = query.Where(o => o.BluetoothManufacturer == Manufacturer);
            if (!string.IsNullOrEmpty(DeviceId))
                query = query.Where(o => o.BluetoothDeviceId == DeviceId);
            if (MinRssi.HasValue)
                query = query.Where(o => o.Rssi >= MinRssi);
            if (From.HasValue)
                query = query.Where(o => o.Timestamp >= From);
            if (To.HasValue)
                query = query.Where(o => o.Timestamp <= To);

            // Sorting
            query = (SortBy, SortOrder.ToLower()) switch
            {
                ("Rssi", "asc") => query.OrderBy(o => o.Rssi),
                ("Rssi", _) => query.OrderByDescending(o => o.Rssi),
                ("DeviceId", "asc") => query.OrderBy(o => o.BluetoothDeviceId),
                ("DeviceId", _) => query.OrderByDescending(o => o.BluetoothDeviceId),
                ("Timestamp", "asc") => query.OrderBy(o => o.Timestamp),
                _ => query.OrderByDescending(o => o.Timestamp)
            };

            // Pagination
            var totalCount = await query.CountAsync();
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            if (Page < 1) Page = 1;
            if (Page > TotalPages) Page = TotalPages;
            Observations = await query.Skip((Page - 1) * PageSize).Take(PageSize).ToListAsync();
        }
    }
}
