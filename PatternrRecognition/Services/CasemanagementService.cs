using AutoMapper;
using Grpc.Core;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.PatternrRecognition.Service;
using Scout.PatternrRecognitionService.PatternLibraryService;

namespace Scout.PatternrRecognitionApi.Services
{
    public class CasemanagementService : Casemanagement.CasemanagementBase
    {
        private readonly ILogger<CasemanagementService> _logger;
        private readonly IPatternRecognitionService _patternRecognitionService;
        private readonly IMapper _mapper;


        public CasemanagementService(ILogger<CasemanagementService> logger, IPatternRecognitionService patternRecognitionService, IMapper mapper)
        {
            _logger = logger;
            _patternRecognitionService = patternRecognitionService;
            _mapper = mapper;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task<PTReply> CaseManagementPattrenRecongnition(CaseManagementRequest request, ServerCallContext context)
        {
            var model = _mapper.Map<CaseManagementInput>(request);
          //  _patternRecognitionService.CaseManagmentPatternRecognitionAsync(model);

            Console.WriteLine($"call grpc pattern recognition ,person id:{model.PersonID}");

            return Task.FromResult(new PTReply
            {
                Message = "person id " + request.PersonID
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task<PTReply> UpdateCaseManagementRiskScore(CaseManagementRequest request, ServerCallContext context)
        {
            var model = _mapper.Map<UpdateCaseManagementRiskScoreInput>(request);
            _patternRecognitionService.UpdateCaseManagementRiskScoreAsync(model);

            Console.WriteLine($"call grpc pattern recognition ,case id:{model.CaseId}");

            return Task.FromResult(new PTReply
            {
                Message = "person id " + request.PersonID
            });
        }
    }
}
