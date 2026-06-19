using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<WealthTrackerDbContext>(options =>
  options.UseSqlite(connectionString)
);

var stockApiKey = builder.Configuration["StockPriceService:ApiKey"];
var cryptoApiKey = builder.Configuration["CryptoPriceService:ApiKey"];

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddTransient<LoggingHandler>();

builder.Services.AddHttpClient<StockPriceServiceClient>(client =>
{
    client.BaseAddress = new Uri("https://finnhub.io/");
    client.DefaultRequestHeaders.Add("Accept", "application/json");
    client.Timeout = TimeSpan.FromSeconds(20);
})
.AddTypedClient(client => new StockPriceServiceClient(client, stockApiKey!));

builder.Services.AddHttpClient<CryptoPriceServiceClient>(client =>
{
    client.BaseAddress = new Uri("https://api.coingecko.com");
    client.DefaultRequestHeaders.Add("x-cg-demo-api-key", cryptoApiKey ?? "");
})
.AddTypedClient(client => new CryptoPriceServiceClient(client));

var app = builder.Build();

// Forces the incoming URL path to be lowercase
app.Use(async (context, next) =>
{
    context.Request.Path = context.Request.Path.Value?.ToLowerInvariant();

    await next();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseRouting();
app.MapControllers();

// app.UseHttpsRedirection();
app.Run();
