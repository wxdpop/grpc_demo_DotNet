using Grpc.Net.Client;
using Scout.Grpc.Client.Test;

Console.WriteLine("Hello, World!");
{
    //var builder = WebApplication.CreateBuilder(args);

    //app.UseEndpoints(endpoints =>
    //{
    //    endpoints.MapGrpcService<GreeterService>();
    //    // 注册新建的gRPC服务 UserService
    //    endpoints.MapGrpcService<UserService>();
    //    endpoints.MapGet("/", async context =>
    //    {
    //        await context.Response.WriteAsync("Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
    //    });
    //});
    string GrpcAddress = "https://localhost:7012";
    {
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
        using (var channel = GrpcChannel.ForAddress(GrpcAddress))
        {
            var client = new Scout.Grpc.Client.Test.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
            var reply = await client.PostCaseChangeAsync(new GetCaseResponse()
            {
                CaseByJson = "{}"
            });

            Console.WriteLine($"PostCaseChange客户端返回结果:{reply.Success}");
        }

        using (var channel = GrpcChannel.ForAddress(GrpcAddress))
        {
            var client = new Scout.Grpc.Client.Test.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
            var reply2 = await client.GetByPersonIDOrCaseIdAsync(new GetCaseRequest()
            {
                CaseId = "",
                PersonID = "B"
            });
            Console.WriteLine($"PostCaseChange客户端返回结果:{reply2.CaseByJson}");
        }
        using (var channel = GrpcChannel.ForAddress(GrpcAddress))
        {
            var client = new Scout.Grpc.Client.Test.CaseManagementGrpcApi.CaseManagementGrpcApiClient(channel);
            var reply3 = await client.UpdataRiskScoreByCaseIdAsync(new UpdataRiskScoreRequest()
            {
                CaseId = "6282bcb4-10f6-452b-9b8e-538b99e33c2d",
                PatternRiskScore = 700,
                PatternType = 1
            });

            Console.WriteLine($"PostCaseChange客户端返回结果:{reply3.Result.Msg}");
        }
    }
}

