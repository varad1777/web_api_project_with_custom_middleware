

using Microsoft.AspNetCore.Mvc;
using System.Xml.Serialization;
using WebApplication1.Models;


namespace WebApplication1.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly string _filePath = Path.Combine("Data", "devices.xml");

        public List<Device> LoadDevices()
        {
            if (!File.Exists(_filePath))
                return new List<Device>();

            using var stream = new FileStream(_filePath, FileMode.Open);
            if (stream.Length == 0) return new List<Device>();

            var serializer = new XmlSerializer(typeof(List<Device>));
            return (List<Device>)serializer.Deserialize(stream);
            // Deseriailize -> xml to object , And return it 
        }

        public void SaveDevices(List<Device> devices)
        {
            using var stream = new FileStream(_filePath, FileMode.Create);
            // just created the stream, with file model create, that is , if 
            // file does not exist create it otherwise override it 

            var serializer = new XmlSerializer(typeof(List<Device>));
            // XmlSerializer ->build in class in object that convert the object into the xml 
            // we make the serializer of it 
            serializer.Serialize(stream, devices);
            // Serialize -> method which convert the object into the object into the xml 

        }

        public List<Device> GetAllWithId()
        {
            return LoadDevices();
        }
        public List<DeviceCreateDto> GetAll()
        {
            var Devices = LoadDevices();
            return Devices.Select(d => new DeviceCreateDto
            {
                DeviceName = d.DeviceName,
                DeviceDescription = d.DeviceDescription,
                ConnectionParameters = d.ConnectionParameters
            }).ToList();
        }


        public Device Add(DeviceCreateDto dto)
        {
            var devices = LoadDevices();
            int newId = devices.Any() ? devices.Max(d => d.DeviceId) + 1 : 1;

            var device = new Device
            {
                DeviceId = newId,
                DeviceName = dto.DeviceName,
                DeviceDescription = dto.DeviceDescription,
                ConnectionParameters = dto.ConnectionParameters
            };

            devices.Add(device);
            SaveDevices(devices);
            return device;
        }

        public Device Update(int id, DeviceCreateDto dto)
        {
            var devices = LoadDevices();
            var device = devices.FirstOrDefault(d => d.DeviceId == id);
            if (device == null) return null;

            device.DeviceName = dto.DeviceName;
            device.DeviceDescription = dto.DeviceDescription;
            device.ConnectionParameters = dto.ConnectionParameters;

            SaveDevices(devices);
            return device;
        }

        public bool Delete(int id)
        {
            var devices = LoadDevices();
            var device = devices.FirstOrDefault(d => d.DeviceId == id);
            if (device == null) return false;

            devices.Remove(device);
            SaveDevices(devices);
            return true;
        }
        public Device isDevicePresent(int id)
        {
            Device device = GetAllWithId().FirstOrDefault(d => d.DeviceId == id);
            //FirstOrDefault -> returns the first element that matches the condition
            // other wise return the default value, like null for reference, 0 for int (value type)

            if (device == null)
                return null;

            return device;
        }
    }
}
