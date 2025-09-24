using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class DeviceCreateDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Device name must be at least 3 characters long.")]
        [MaxLength(50, ErrorMessage = "Device name cannot exceed 50 characters.")]
        public string DeviceName { get; set; }

        public string DeviceDescription { get; set; }

        public List<ConnectionParameter> ConnectionParameters { get; set; } = new();
    }
}
