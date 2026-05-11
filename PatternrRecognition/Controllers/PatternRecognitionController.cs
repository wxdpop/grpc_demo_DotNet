using Microsoft.AspNetCore.Mvc;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.Common.Output;
using Scout.PatternrRecognitionService.PatternLibraryService;
using Scout.Common.Eamil;
using System.Net.Mail;
using System.Text;

namespace Scout.PatternrRecognitionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatternRecognitionController
    {
        private readonly ILogger _logger;
        private readonly IPatternRecognitionService _patternRecognitionService;
        public PatternRecognitionController(IPatternRecognitionService patternRecognitionService)
        {
            this._patternRecognitionService = patternRecognitionService;
        }

        [HttpGet]
        public async Task<IResponseOutput> GetPatternLibrarys()
        {
            return null;
          //  return await _patternRecognitionService.GetPatternLibrarysAsync();
        }


        [HttpPost]
        [Route("Update-Case-Management-Risk-Score")]
        public async Task<IResponseOutput> UpdateCaseManagementRiskScore(UpdateCaseManagementRiskScoreInput input)
        {
            return await _patternRecognitionService.UpdateCaseManagementRiskScoreAsync(input); 
        }
    }
}
