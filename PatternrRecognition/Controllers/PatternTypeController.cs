using Microsoft.AspNetCore.Mvc;
using Scout.CaseManagement.DTO.PatternType;
using Scout.Common.Output;
using Scout.PatternrRecognitionService.PatternTypeService;

namespace Scout.PatternrRecognitionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatternTypeController
    {
        private readonly ILogger _logger;
        private readonly IPatternTypeService _patternTypeService;
        public PatternTypeController(IPatternTypeService patternTypeService)
        {
            this._patternTypeService = patternTypeService;
        }

        [HttpGet]
        [Route("Get-Pattern-Types")]
        public async Task<IResponseOutput> GetPatternTypes()
        {
            return await _patternTypeService.GetPatternTypesAsync();
        }


        [HttpPost]
        [Route("Add-Pattern-Type")]
        public async Task<IResponseOutput> AddPatternType(PatternTypeInput input)
        {
            return await _patternTypeService.AddPatternTypeAsync(input);
        }


    }
}
