using Microsoft.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.CustomSchemaIds(type => type.ToString()));

var databaseFolderLocation = Path.Combine(Directory.GetParent(builder.Environment.ContentRootPath).FullName, "PlanetCoreNative.DAL\\Database");
var databaseConnectionString = builder.Configuration.GetConnectionString("PlanetCoreNativeDBConnectionString").Replace("{DatabaseFolder}", databaseFolderLocation);

builder.Services.AddCors(options =>
{
    //options.AddDefaultPolicy(
    //    policy =>
    //    {
    //        policy
    //            //.WithOrigins("http://localhost:3000")
    //            .AllowAnyOrigin()
    //            .AllowAnyHeader()
    //            .AllowAnyMethod();
    //            //.WithHeaders(HeaderNames.ContentType, "application/json");
    //            //.WithOrigins("https://*.example.com");
    //            //.WithExposedHeaders("x-custom-header");
    //    });
    options.AddPolicy("RadixPlanetPolicy", policy =>
    {
        policy
            //.WithOrigins("https://radixplanet.com", "https://www.radixplanet.com")
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("RadixPlanetPolicy");

// Configure the HTTP request pipeline.
bool startAgents;
app.UseSwagger();
app.UseSwaggerUI(options => options.DisplayRequestDuration());
if (app.Environment.IsDevelopment())
{
    var isConnectedToLocalDB = databaseConnectionString.Contains("(LocalDB)");
    startAgents = isConnectedToLocalDB;
}
else
{
    startAgents = true;
}
await PlanetCoreNative.Gateway.API.CodeBase.BasicData.InitializeAsync(app.Lifetime.ApplicationStarted, app.Lifetime.ApplicationStopping, databaseConnectionString, startAgents);


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
