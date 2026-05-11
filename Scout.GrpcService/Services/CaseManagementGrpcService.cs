using Grpc.Core;
using Newtonsoft.Json;
using Scout.CaseManagement.Model;
using Scout.CaseManagementService;
using Scout.GrpcService;
using Scout.PatternrRecognitionService.PatternLibraryService;

namespace Scout.GrpcService.Services
{
    public class CaseManagementGrpcService : CaseManagementGrpcApi.CaseManagementGrpcApiBase
    {
        private readonly ILogger<CaseManagementGrpcService> _logger;
        private readonly ICaseManagementService _caseManagementService;
        private readonly IPatternRecognitionService _patternRecognitionService;
        public CaseManagementGrpcService(ILogger<CaseManagementGrpcService> logger, 
            ICaseManagementService caseManagementService
            ,IPatternRecognitionService patternRecognitionService
            )
        {
            _logger = logger;
            _caseManagementService = caseManagementService;
            _patternRecognitionService = patternRecognitionService;
        }
        /// <summary>
        /// Get case information based on PersonIDOrCaseId
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task<GetCaseResponse> GetByPersonIDOrCaseId(GetCaseRequest request, ServerCallContext context)
        {
            var Json = _caseManagementService.GetByPersonIDOrCaseId(request.CaseId, request.PersonID);
            Console.WriteLine($"Get case information based on PersonIDOrCaseId：{Json}");
            return Task.FromResult(new GetCaseResponse
            {
                CaseByJson = Json
            });
        }
        /// <summary>
        /// Updata RiskScore
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task<UpdataRiskScoreResponse> UpdataRiskScoreByCaseId(UpdataRiskScoreRequest request, ServerCallContext context)
        {
            var res = _caseManagementService.UpdataRiskScoreByCaseId(request.CaseId, Convert.ToInt16(request.PatternRiskScore),  (request.PatternType));
            Console.WriteLine($"UpdataRiskScore Response：{JsonConvert.SerializeObject(res)}");
            return Task.FromResult(new UpdataRiskScoreResponse
            {
                Result = new ApiResult()
                {
                    Status = (int)res.Status,
                    Msg = res.Msg
                }
            });
        }
        /// <summary>
        /// CaseManagementService data push
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task<PostCaseChangeResponse> PostCaseChange(GetCaseResponse request, ServerCallContext context)
        {
            

            var Response = new PushDataRequestModel();
            if (!string.IsNullOrWhiteSpace(request.CaseByJson))
            {
                Response = JsonConvert.DeserializeObject<PushDataRequestModel>(request.CaseByJson);
            }
            Console.WriteLine($"CaseManagementService  Request：{request.CaseByJson}");
            //...
            //PatternRecognition数据处理业务逻辑
            Console.WriteLine($"CaseManagementService data request：{request.CaseByJson}");


            _patternRecognitionService.CaseManagmentPatternRecognitionAsync(Response);
              
            return Task.FromResult(new PostCaseChangeResponse
            {
                Success = true
            });
        }
    }
}
