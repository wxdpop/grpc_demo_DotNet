using Microsoft.AspNetCore.Mvc;
using Scout.Common.Output;
using Scout.PatternrRecognitionService.PatternLibraryService;

namespace Scout.PatternrRecognitionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatternLibraryController
    {
        private readonly ILogger _logger;
        private readonly IPatternLibraryService _patternLibraryService;
        public PatternLibraryController(IPatternLibraryService patternLibraryService)
        {
            this._patternLibraryService = patternLibraryService;
        }

        [HttpGet]
        [Route("Get-Pattern-Librarys")]
        public async Task<IResponseOutput> GetPatternLibrarys()
        {
            return await _patternLibraryService.GetPatternLibrarysAsync();
        }


        [HttpPost]
        [Route("Add-Pattern-Library")]
        public async Task<IResponseOutput> AddPatternLibrary(string tagName)
        {
            return await _patternLibraryService.AddPatternLibraryAsync(tagName);
        }


    }
}
