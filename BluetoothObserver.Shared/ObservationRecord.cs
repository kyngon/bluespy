using System;
using System.ComponentModel.DataAnnotations;

namespace BluetoothObserver.Shared
{
    public class ObservationRecord
    {
        [Key]
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }
        [Required]
        public string BluetoothDeviceId { get; set; } = string.Empty;
        public string? BluetoothManufacturer { get; set; }
        [Required]
        public string ClientId { get; set; } = string.Empty;
        public int? Rssi { get; set; }
        public string? DeviceName { get; set; }
        public string? ObservationType { get; set; }
        public string? Location { get; set; }
        public string? Metadata { get; set; }
    }
}
