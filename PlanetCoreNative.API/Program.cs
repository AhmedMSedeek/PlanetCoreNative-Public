var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.CustomSchemaIds(type => type.ToString()));
var databaseFolderLocation = Path.Combine(Directory.GetParent(builder.Environment.ContentRootPath).FullName, "PlanetCoreNative.DAL\\Database");
var databaseConnectionString = builder.Configuration.GetConnectionString("PlanetCoreNativeDBConnectionString").Replace("{DatabaseFolder}", databaseFolderLocation);
var app = builder.Build();

// Configure the HTTP request pipeline.
bool startAgents;
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.DisplayRequestDuration());
}
await PlanetCoreNative.API.CodeBase.BasicData.InitializeAsync(databaseConnectionString);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
