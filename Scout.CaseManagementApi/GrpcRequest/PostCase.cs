using Grpc.Net.Client;
using Scout.CaseManagementApi.Protos;

namespace Scout.CaseManagementApi.GrpcRequest
{
    public class PostCase
    {
        public static string GrpcAddress = "";
        public static void AddGrpcAddress(string GrpcUrl)
        {
            GrpcAddress = GrpcUrl;
        }
        /// <summary>
        /// Post Data By Grpc
        /// </summary>
        /// <param name="jsonCase"></param>
        public async void PostCaseChange(string jsonCase)
        {
            try
            {
                using (var channel = GrpcChannel.ForAddress(GrpcAddress))
                {
                    var client = new Protos.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
                    var reply = await client.PostCaseChangeAsync(new GetCaseResponse()
                    {
                        CaseByJson = jsonCase
                    });

                    Console.WriteLine($"PostCaseChange client result data:{reply.Success}");
                }
            }
            catch (Exception ex)
            {

              
            }
          
        }
    }
}
