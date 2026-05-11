using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Configuration;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.PatternrRecognition.Service;
using System.Threading.Tasks;
using AutoMapper;
using Scout.GrpcService;

namespace Scout.PatternrRecognition.Grpc.Client
{
    /// <summary>
    /// grpc request case management service
    /// </summary>
    public class CaseManagementGrpcService : ICaseManagementGrpcService
    {
        private readonly IConfiguration _configuration;
        private string host;
        private string portString;
        private readonly IMapper _mapper;


        public CaseManagementGrpcService(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;

            host = _configuration.GetSection("CaseManagementGrpcUrl:host").Value;
            portString = _configuration.GetSection("CaseManagementGrpcUrl:port").Value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<bool> CaseManagementPattrenRecongnitionAsync(CaseManagementRequest request)
        {


            int.TryParse(portString, out int port);

            Channel channel = new Channel(host, port, ChannelCredentials.Insecure);// channelCredentials);

            await channel.ConnectAsync().ContinueWith((task) =>
            {
                if (task.Status == TaskStatus.RanToCompletion)
                    Console.WriteLine("The client connected successfully");
            });

            var client = new Casemanagement.CasemanagementClient(channel);

            var response = client.CaseManagementPattrenRecongnition(request);

            Console.WriteLine(response.Message);

            channel.ShutdownAsync().Wait();

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UpdateCaseManagementRiskScoreAsync(UpdataRiskScoreRequest request)
        {
            //var model = _mapper.Map<CaseManagementRequest>(request);


            try
            {
                string GrpcAddress = _configuration.GetSection("GrpcService:ServiceUrl").Value;
                using (var channel = GrpcChannel.ForAddress(GrpcAddress))
                {
                    //    var client = new Scout.GrpcService.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
                    //    var response = client.UpdataRiskScoreByCaseId(request);


                    var client = new Scout.GrpcService.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
                    var reply =   client.UpdataRiskScoreByCaseId(request);

                    Console.WriteLine($"PostCaseChange request result:{reply.Result}");
                }
            }
            catch (Exception ex)
            {


            }


            //}

            //try
            //{
            //    int.TryParse(portString, out int port);

            //    Channel channel = new Channel(host, port, ChannelCredentials.Insecure);// channelCredentials);

            //    await channel.ConnectAsync().ContinueWith((task) =>
            //    {
            //        if (task.Status == TaskStatus.RanToCompletion)
            //            Console.WriteLine("The client connected successfully");
            //    });


            //    //  var client = new Casemanagement.CasemanagementClient(channel);

            //    // var response = client.CaseManagementPattrenRecongnition(model);

            //    var client = new Scout.GrpcService.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
            //    var response = client.UpdataRiskScoreByCaseId(request);

            //    Console.WriteLine(response.Result);

            //    channel.ShutdownAsync().Wait();
            //}
            //catch (Exception ex)
            //{

              
            //}

          

            return true;
        }

        public static void DoCasemanageement(Casemanagement.CasemanagementClient client, CaseManagementRequest request)
        {
            // var request = new GreetingRequest() { Greeting = greeting };
            var response = client.CaseManagementPattrenRecongnition(request);

            Console.WriteLine(response.Message);
        }
    }
}