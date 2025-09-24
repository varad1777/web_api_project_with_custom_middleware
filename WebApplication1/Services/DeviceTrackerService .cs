using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IDeviceTrackerService
    {
        // this is just a  interface
        void TrackRUD(Device device); // tract READ, UPDATE, DELETE
        IReadOnlyCollection<Device> GetTrackedDevices(); // collection just for reading..
    }

    public class DeviceTrackerService : IDeviceTrackerService
    {
        private readonly HashSet<Device> _rudDevices = new();

        public void TrackRUD(Device device)
        {
            _rudDevices.Add(device); // HashSet ensures distinct entries
        }

        public IReadOnlyCollection<Device> GetTrackedDevices() => _rudDevices;
    }
}
