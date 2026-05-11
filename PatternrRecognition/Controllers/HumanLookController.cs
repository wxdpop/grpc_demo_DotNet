using Microsoft.AspNetCore.Mvc;
using Scout.PatternRecognition.Model.Alert;
using Scout.Common.Output;
using Scout.PatternrRecognitionService.HumanLoopService;
using Scout.PatternRecognition.Model.HumanLook;

namespace Scout.PatternrRecognitionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HumanLoopController
    {
        private readonly ILogger _logger;
        private readonly IHumanLoopService _alertService;
        public HumanLoopController(IHumanLoopService alertService)
        {
            this._alertService = alertService;
        }

        [HttpGet]
        [Route("Get-Tasks")]
        public async Task<IResponseOutput> GetTasks()
        {
            return await _alertService.GetHumanLoopsAsync();
        }


        [HttpPost]
        [Route("Add-Human-Loop")]
        public async Task<IResponseOutput> AddHumanLoop(HumanLookTaskInput entity)
        {
            return await _alertService.AddHumanLoopAsync(entity);
        }

        [HttpPut]
        [Route("Update-Human-Loop-Risk")]
        public async Task<IResponseOutput> UpdateHumanLoopRisk(HumanLookTaskUpdate entity)
        {
            return await _alertService.UpdateHumanLoopRiskAsync(entity);
        }
    }
}
