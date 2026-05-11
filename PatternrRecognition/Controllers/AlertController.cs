using Microsoft.AspNetCore.Mvc;
using Scout.PatternRecognition.Model.Alert;
using Scout.Common.Output;
using Scout.PatternrRecognitionService.PatternLibraryService;

namespace Scout.PatternrRecognitionApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlertController
    {
        private readonly ILogger _logger;
        private readonly IAlertService _alertService;
        public AlertController(IAlertService alertService)
        {
            this._alertService = alertService;
        }

        [HttpGet]
        [Route("Get-Alerts")]
        public async Task<IResponseOutput> GetAlerts()
        {
            return await _alertService.GetAlertsAsync();
        }


        [HttpPost]
        [Route("Add-Alert")]
        public async Task<IResponseOutput> AddAlert(AlertEntity entity)
        {
            return await _alertService.AddAlertAsync(entity);
        }


    }
}
