using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly IDeviceService deviceService;

        public DevicesController( IDeviceService deviceService)
        {
            this.deviceService = deviceService;
        }

        // in above code 
        // we can see that in deviceServices we have various services 
        // on which the this current controller is depends 
        // thats why the current controller is depends on this perticular class 


        


        // lets create the api to get all the devices 
        [HttpGet]
        public ActionResult GetDevices()
        {
            var devices = deviceService.GetAll();
            return Ok(devices);
        }

      
        // lets create the post api to send the data in xml 
        [HttpPost]
        public ActionResult CreateDevice([FromBody] DeviceCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            // checking the model state is valid or not using data annotations 
            // other vise sending the bad req, 

            var device = deviceService.Add(dto);
            return CreatedAtAction(nameof(GetDeviceById), new { id = device.DeviceId }, device);
            // above methid set the http code 201
            // and return the created object 

        }

        // GET: api/devices/{id}
        [HttpGet("{id}")]
        public ActionResult<Device> GetDeviceById(int id)
        {
            var device = deviceService.GetAllWithId().FirstOrDefault(d => d.DeviceId == id);
            //FirstOrDefault -> returns the first element that matches the condition
            // other wise return the default value, like null for reference, 0 for int (value type)

            // we are not sending id from the server 

            if (device == null)
                return NotFound(new { Message = "Device not found" });

            var DeviceToSend = new DeviceCreateDto()
            {
                DeviceName = device.DeviceName,
                DeviceDescription = device.DeviceDescription,
                ConnectionParameters = device.ConnectionParameters
            };


            return Ok(DeviceToSend);
        }

        // PUT: api/devices/{id}
        [HttpPut("{id}")]
        public ActionResult<Device> UpdateDevice(int id, [FromBody] DeviceCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedDevice = deviceService.Update(id, dto);
            if (updatedDevice == null)
                return NotFound(new { Message = "Device not found" });

            return Ok(updatedDevice);
        }

        // DELETE: api/devices/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteDevice(int id)
        {
            var success = deviceService.Delete(id);
            if (!success)
                return NotFound(new { Message = "Device not found" });

            return Ok(new { Message = "Device deleted successfully" });
        }



        // just to see the tractked devices 
        [HttpGet("tracked")]
        public ActionResult GetTrackedDevices([FromServices] IDeviceTrackerService tracker)
        {
            var tracked = tracker.GetTrackedDevices();
            return Ok(new { tracked });
        }

    }
}
