using Scout.PatternRecognition.Model.Alert;
using Scout.Common.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scout.PatternRecognition.Model.HumanLook;

namespace Scout.PatternrRecognitionService.HumanLoopService
{
    public interface IHumanLoopService
    {
        Task<IResponseOutput> GetHumanLoopsAsync();
        Task<IResponseOutput> AddHumanLoopAsync(HumanLookTaskInput entity);
        Task<IResponseOutput> UpdateHumanLoopRiskAsync(HumanLookTaskUpdate entity);
    }
}
