using System.ComponentModel.DataAnnotations;

namespace BluetoothObserver.Server.Models
{
    public class ObservationBatchRequest
    {
        [Required]
        public List<ObservationRequest> Observations { get; set; } = new();
    }
}
