using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace WebApplication1.Models
{
    public class ConnectionParameter
    {
        [Required]
        [RegularExpression(@"^0x[0-9A-Fa-f]+$", ErrorMessage = "Register Address must be a valid hexadecimal starting with 0x.")]
        [XmlElement("RegisterAddress")]
        public string RegisterAddress { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Baud rate must be positive.")]
        [XmlElement("BaudRate")]
        public int BaudRate { get; set; }

        [Range(0, 1, ErrorMessage = "Parity must be 0 or 1.")]
        [XmlElement("Parity")]
        public int Parity { get; set; }
    }
}
