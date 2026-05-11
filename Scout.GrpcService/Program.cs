using BaseDB.Services;
using Scout.CaseManagementService;
using Scout.Common.Redis;
using Scout.GrpcService.Services;
using Scout.PatternrRecognitionService.PatternLibraryService;
using System.Reflection;
using CaseManagementService = Scout.CaseManagementService.CaseManagementService;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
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


var csredis = new CSRedis.CSRedisClient(configuration.GetSection("redis:connectionString").Value);
RedisHelper.Initialization(csredis);


builder.Services.AddSingleton<Scout.PatternrRecognition.Grpc.Client.ICaseManagementGrpcService, Scout.PatternrRecognition.Grpc.Client.CaseManagementGrpcService>();
//builder.Services.AddSingleton<IPatternRecognitionService, PatternRecognitionService>();
builder.Services.AddSingleton<IAssessmentRulesService, AssessmentRulesService>();
builder.Services.AddSingleton<IAlertService, AlertService>();
builder.Services.AddSingleton<IPatternLibraryService, PatternLibraryService>();
builder.Services.AddSingleton<Scout.PatternrRecognitionService.PatternTypeService.IPatternTypeService, Scout.PatternrRecognitionService.PatternTypeService.PatternTypeService>();
builder.Services.AddSingleton<IPatternRecognitionService, PatternRecognitionService>();
builder.Services.AddSingleton<Scout.PatternrRecognitionService.HumanLoopService.IHumanLoopService, Scout.PatternrRecognitionService.HumanLoopService.HumanLoopService>();

builder.Services.AddSingleton<IRedisCache, RedisCache>();


builder.Services.AddSingleton<ICaseManagementService, CaseManagementService>();

// Additional configuration is required to successfully run gRPC on macOS.
// For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682

// Add services to the container.
builder.Services.AddGrpc();

#region  automap 
var serviceAssembly = Assembly.Load("Scout.PatternRecognitionApi");
builder.Services.AddAutoMapper(serviceAssembly);

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<CaseManagementGrpcService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
