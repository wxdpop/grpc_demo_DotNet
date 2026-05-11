using Scout.GrpcService;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.PatternrRecognition.Service;

namespace Scout.PatternrRecognition.Grpc.Client
{
    public interface ICaseManagementGrpcService
    {
        Task<bool> UpdateCaseManagementRiskScoreAsync(UpdataRiskScoreRequest request);
        Task<bool> CaseManagementPattrenRecongnitionAsync(CaseManagementRequest request);
    }
}
