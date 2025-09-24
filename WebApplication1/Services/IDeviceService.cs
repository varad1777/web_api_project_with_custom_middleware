using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IDeviceService
    {

        List<Device> LoadDevices();
        void SaveDevices(List<Device> devices);
        List<DeviceCreateDto> GetAll();
        List<Device> GetAllWithId();
        Device Add(DeviceCreateDto dto);
        Device Update(int id, DeviceCreateDto dto);
        Device isDevicePresent(int id);
        bool Delete(int id);

    }
}
