using System.Collections.Generic;
using System.Xml.Serialization;


namespace WebApplication1.Models
{
    public class Device
    {
        [XmlElement("DeviceId")]
        public int DeviceId { get; set; }

        [XmlElement("DeviceName")]
        public string DeviceName { get; set; }

        [XmlElement("DeviceDescription")]
        public string DeviceDescription { get; set; }

        [XmlArray("ConnectionParameters")]
        [XmlArrayItem("ConnectionParameter")]
        public List<ConnectionParameter> ConnectionParameters { get; set; } = new();


        // these two methods has to be override because, 
        // the object we are using is the complex object 

        public override bool Equals(object obj)
        {
            if (obj is Device other)
                return this.DeviceId == other.DeviceId;  // compare only by ID
            return false;
        }

        public override int GetHashCode()
        {
            return DeviceId.GetHashCode(); // hash only by ID
        }


    }


}
