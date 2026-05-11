using Scout.PatternRecognition.Model.Alert;
using Scout.Common.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternrRecognitionService.PatternLibraryService
{
    public interface IAlertService
    {
        Task<IResponseOutput> GetAlertsAsync();
        Task<IResponseOutput> AddAlertAsync(AlertEntity entity);

    }
}
