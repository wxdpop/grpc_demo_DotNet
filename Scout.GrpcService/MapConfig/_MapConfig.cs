using AutoMapper;
using Scout.PatternRecognition.Model.Alert;
using Scout.PatternRecognition.Model.HumanLook;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.PatternrRecognition.Service;

namespace Scout.PatternRecognitionApi.MapConfig
{
    public class MapConfig : Profile
    {
        public MapConfig()
        {
          //  CreateMap<Scout.PatternrRecognition.Service.CaseManagementRequest, CaseManagementInput>().ReverseMap();
         //   CreateMap<CaseManagementRequest, UpdateCaseManagementRiskScoreInput>().ReverseMap();

            CreateMap<HumanLookTaskInput, HumanLoopTaskEntity>().ReverseMap();

          // CreateMap<PushDataRequestModel,>().re

        }
    }
}
