using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// injecting the dependency 
builder.Services.AddSingleton<IDeviceService , DeviceService>();
// we have created the service for the accessing the distinct devies , so we need to just 
// registering the service in the program.cs as singleton service 
builder.Services.AddSingleton<IDeviceTrackerService, DeviceTrackerService>();





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();


// after creating the middleware 
// we also need to registered the middleware ..
app.UseMiddleware<WebApplication1.Middlewares.DeviceTrackingMiddleware>();
app.MapControllers();

app.Run();



// lets see how the dependency injection can be work 
// dependency injection is basically used to to have the loosely coupled applications 


// this is the process in which we are injecting the object of the class, that depends on the class 

// we can imlement the dependency injection in three type 
// constructor injection 
// property injection 
// method injection 


// now lets see the dependency injection here with interfaces 
// we have already created the services 
// lets create the interface and perform some abstraction 
// after interface 
// we need to inject the dependency 
// we have injected the dependency using the 
// builder.Services.AddSingleton<IDeviceService , DeviceService>(); this line 
// this line tells us that 
// whenever some class ask for the instace of the IDeviceService Interface 
// gives the object of the DevicesService Class 

// here we have used the 
// AddSingleton -> one instance is created for entire life time of the project 
// there are other two type like 

//  transient -> A new instance is created every time the service is requested or injected.

// scoped ->  A single instance is created per specific "scope" and reused within that scope.
// In web applications, this scope typically corresponds to a single HTTP request.







