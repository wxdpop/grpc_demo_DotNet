using Scout.Common.Redis;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Reflection;
using Scout.PatternrRecognitionService.PatternLibraryService;
using Scout.PatternrRecognitionApi.Services;
using Scout.PatternrRecognition.Grpc.Client;
using Scout.PatternrRecognitionService.HumanLoopService;
using Scout.PatternrRecognitionService.PatternTypeService;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();




var builderConfig = new ConfigurationBuilder()
            .AddJsonFile($"appsettings.json", true, true)
            //   .AddJsonFile($"appsettings.{environmentName}.json", true, true)
            .AddEnvironmentVariables();
var configuration = builderConfig.Build();



var csredis = new CSRedis.CSRedisClient(configuration.GetSection("redis:connectionString").Value);
RedisHelper.Initialization(csredis);
builder.Services.AddSingleton<IRedisCache, RedisCache>();


builder.Services.AddSingleton<IAssessmentRulesService, AssessmentRulesService>();
builder.Services.AddSingleton<IAlertService, AlertService>();
builder.Services.AddSingleton<IPatternLibraryService, PatternLibraryService>();
builder.Services.AddSingleton<IPatternTypeService, PatternTypeService>();
builder.Services.AddSingleton<IPatternRecognitionService, PatternRecognitionService>();
builder.Services.AddSingleton<IHumanLoopService, HumanLoopService>();

builder.Services.AddSingleton<IRedisCache, RedisCache>();


builder.Services.AddSingleton<ICaseManagementGrpcService, CaseManagementGrpcService>();

#region grpc

builder.Services.AddGrpc(p => { 
   
});

#endregion


#region  automap 
var serviceAssembly = Assembly.Load("Scout.PatternRecognitionApi"); 
builder.Services.AddAutoMapper(serviceAssembly);

#endregion

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    
    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
    
    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
   
    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss:fff";
    
    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
});

var app = builder.Build();


#region grpc

app.MapGrpcService<CasemanagementService>(); 
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");


#endregion

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

// app.UseHttpsRedirection();

//app.UseAuthorization();

app.MapControllers();

app.Run();
