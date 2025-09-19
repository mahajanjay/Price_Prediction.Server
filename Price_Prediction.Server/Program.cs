using Price_Prediction.Server.Hubs;
using Price_Prediction.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add SignalR
builder.Services.AddSignalR();

// Register WebSocket background service
builder.Services.AddHostedService<BinanceWebSocketService>();

// Add CORS services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // ?? Must match your Angular dev server
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // ?? Required for cookies/auth
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Apply CORS policy before mapping endpoints
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();
app.MapHub<PriceHub>("/priceHub");

app.Run();
