using MarsRoverSolution.Services; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services
builder.Services.AddScoped<IInputValidatorService, InputValidatorService>();
builder.Services.AddScoped<IInputParserService, InputParserService>();
builder.Services.AddScoped<IRoverService, RoverService>();

// Enable CORS for Angular frontend (http://localhost:4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200") 
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Allow Angular frontend to call API
app.UseCors("AllowAngularClient");

app.UseAuthorization();

app.MapControllers();

app.Run();
