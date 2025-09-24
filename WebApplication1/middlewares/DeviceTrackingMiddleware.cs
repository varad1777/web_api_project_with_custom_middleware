using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Middlewares
{
    public class DeviceTrackingMiddleware
    {

        // now this is middleware 

        private readonly RequestDelegate _next; // RequestDelegate is just the delegate type in core 
        private readonly IDeviceService deviceService;
        public DeviceTrackingMiddleware(RequestDelegate next, IDeviceService deviceService)
        {
            _next = next; // whatever comes in the pipeline in middleware it will be the sequence of delegates 
            this.deviceService = deviceService;
        }

        public async Task Invoke(HttpContext context, IDeviceTrackerService tracker)
        {
            // RequestDelegate -> the constructor of this middleware take the next as RequestDelegate
            // which has the Invoke , it will be the entry point for this middleware 
            // asp .net core call it for every HTTP req, goes through the pipeline 

            


            // Capture only RUD operations on "devices"
            if (context.Request.Path.StartsWithSegments("/api/devices") &&
                (context.Request.Method == HttpMethods.Get ||
                 context.Request.Method == HttpMethods.Put ||
                 context.Request.Method == HttpMethods.Delete))
            {
                // Try to extract device id from route (if present)
                var idSegment = context.Request.Path.Value?.Split('/').LastOrDefault();
                if (int.TryParse(idSegment, out int deviceId))
                {
                    Device existsedDevice = deviceService.isDevicePresent(deviceId); // check in XML/DB
                    Console.WriteLine(existsedDevice);
                    if (existsedDevice != null)
                    {
                        tracker.TrackRUD(existsedDevice);
                    }
                    
                }
            }

            await _next(context);
        }
    }

   
}
