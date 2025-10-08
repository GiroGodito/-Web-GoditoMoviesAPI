using GoditoMoviesAPI;
using GoditoMoviesAPI.IRepository;

var builder = WebApplication.CreateBuilder(args);
//SERVICES AREA (what app can do, not necessarily in order)

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOutputCache(options => options.DefaultExpirationTimeSpan = TimeSpan.FromSeconds(60));
builder.Services.AddTransient<IGenreRepository, inMemoryRepository>();

var app = builder.Build();
//MIDDLE WARES (ordered, how app does it step by step)

//useHTTPRedirection (not necessary but required and recommended)

app.UseSwagger();

app.UseSwaggerUI();

app.UseOutputCache();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
