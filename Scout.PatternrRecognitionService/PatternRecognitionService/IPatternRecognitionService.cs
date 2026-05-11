using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.Common.Output;
using Scout.CaseManagement.Model;

namespace Scout.PatternrRecognitionService.PatternLibraryService
{
    public interface IPatternRecognitionService
    {
        Task<IResponseOutput> CaseManagmentPatternRecognitionAsync(PushDataRequestModel input);
        Task<IResponseOutput> UpdateCaseManagementRiskScoreAsync(UpdateCaseManagementRiskScoreInput input);
    }
}
