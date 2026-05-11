using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using BaseDB.Services;
using Scout.CaseManagementService;
using Scout.CaseManagementApi.GrpcRequest;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowOrigins", builder => builder.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin().AllowCredentials());
});
builder.Services.AddMvc(opction => opction.EnableEndpointRouting = false);


var builderConfig = new ConfigurationBuilder()
            .AddJsonFile($"appsettings.json", true, true)
            //   .AddJsonFile($"appsettings.{environmentName}.json", true, true)
            .AddEnvironmentVariables();
var configuration = builderConfig.Build();
MongoDbHelper.AddDataBase(configuration["DataBase:ConnectionString_mongoDB"], "mongodb");
PostCase.AddGrpcAddress(configuration["GrpcService:ServiceUrl"]);
builder.Services.AddSingleton<ICaseManagementService, CaseManagementService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();
app.UseMvc(routes =>
{
    routes.MapRoute(
        name: "default",
        template: "api/{controller}/{action}/{id?}");
});

app.Run();
