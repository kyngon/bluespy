using BluetoothObserver.Server.Data;
using BluetoothObserver.Server.Models;
using BluetoothObserver.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BluetoothObserver.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ObservationsController : ControllerBase
    {
        private readonly ObservationContext _context;
        private readonly IConfiguration _config;
        public ObservationsController(ObservationContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }


        [HttpPost]
        public async Task<IActionResult> Post([FromBody] List<ObservationRequest> requests, [FromHeader(Name = "X-Api-Key")] string? apiKey)
        {
            var expectedKey = _config["ApiKey"];
            if (string.IsNullOrEmpty(expectedKey) || apiKey != expectedKey)
                return Unauthorized("Invalid or missing API key.");

            if (requests == null || requests.Count == 0)
                return BadRequest("No observations provided.");

            var records = new List<ObservationRecord>();
            foreach (var request in requests)
            {
                // Optionally: validate each request (ModelState is not used for lists)
                if (string.IsNullOrWhiteSpace(request.BluetoothDeviceId) || string.IsNullOrWhiteSpace(request.ClientId))
                    return BadRequest("BluetoothDeviceId and ClientId are required for each observation.");

                records.Add(new ObservationRecord
                {
                    Timestamp = request.Timestamp,
                    BluetoothDeviceId = request.BluetoothDeviceId,
                    BluetoothManufacturer = request.BluetoothManufacturer,
                    ClientId = request.ClientId,
                    Rssi = request.Rssi,
                    DeviceName = request.DeviceName,
                    ObservationType = request.ObservationType,
                    Location = request.Location,
                    Metadata = request.Metadata
                });
            }
            _context.Observations.AddRange(records);
            await _context.SaveChangesAsync();
            return Ok(records);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string? clientId, [FromQuery] string? manufacturer, [FromQuery] string? deviceId, [FromQuery] int? minRssi, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var query = _context.Observations.AsQueryable();
            if (!string.IsNullOrEmpty(clientId))
                query = query.Where(o => o.ClientId == clientId);
            if (!string.IsNullOrEmpty(manufacturer))
                query = query.Where(o => o.BluetoothManufacturer == manufacturer);
            if (!string.IsNullOrEmpty(deviceId))
                query = query.Where(o => o.BluetoothDeviceId == deviceId);
            if (minRssi.HasValue)
                query = query.Where(o => o.Rssi >= minRssi);
            if (from.HasValue)
                query = query.Where(o => o.Timestamp >= from);
            if (to.HasValue)
                query = query.Where(o => o.Timestamp <= to);
            var results = await query.OrderByDescending(o => o.Timestamp).ToListAsync();
            return Ok(results);
        }
    }
}
