using Scout.CaseManagement.DTO.PatternType;
using Scout.Common.Output;
using System;
 
namespace Scout.PatternrRecognitionService.PatternTypeService
{
    public interface IPatternTypeService
    {
        Task<IResponseOutput> GetPatternTypesAsync();
        Task<IResponseOutput> AddPatternTypeAsync(PatternTypeInput input);


    }
}
