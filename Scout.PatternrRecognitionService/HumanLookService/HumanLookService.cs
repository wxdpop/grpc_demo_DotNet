using Newtonsoft.Json;
using Scout.CaseManagement.DTO.PatternLibrary;
using Scout.PatternRecognition.Model.Alert;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.Common.Output;
using Scout.Common.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scout.PatternRecognition.Model.HumanLook;
using AutoMapper;
using Scout.PatternRecognition.Model.HumanLook;
using Scout.PatternrRecognition.Grpc.Client;
using Scout.GrpcService;

namespace Scout.PatternrRecognitionService.HumanLoopService
{
    public class HumanLoopService : IHumanLoopService
    {
        private readonly IRedisCache _redisCache;
        private readonly IMapper _mapper;
        private readonly ICaseManagementGrpcService _caseManagementGrpcService;
        public HumanLoopService(IRedisCache redisCache, IMapper mapper,
            ICaseManagementGrpcService caseManagementGrpcService
            )
        {
            this._redisCache = redisCache;
            this._mapper = mapper;
            this._caseManagementGrpcService = caseManagementGrpcService;
        }
        /// <summary>
        /// GetHumanLoopsAsync
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> GetHumanLoopsAsync()
        {
            //  var list = await RedisHelper.ZRangeAsync<List<AlertEntity>>(CacheKey.Alert, 0, -1);
            var list = await RedisHelper.ZRangeAsync<HumanLoopTaskEntity>(CacheKey.Human, 0, -1);

            return ResponseOutput.Ok(list);
        }

        /// <summary>
        ///AddHumanLoopAsync
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> AddHumanLoopAsync(HumanLookTaskInput entity)
        {
            var model = _mapper.Map<HumanLoopTaskEntity>(entity);

            string key = $"{CacheKey.Human}{entity.PersonId}";

            var currDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss:ff");

            model.TaskId = Guid.NewGuid().ToString().Replace("-", "");
            model.PatternTimeStamp = currDate;
            model.TaskClose = false;

            string currScore = currDate.Replace("-", "").Replace(" ", "").Replace(":", "");
            decimal datetimestamp = decimal.Parse(currScore);
            //       decimal.TryParse(currScore, out decimal datetimestamp);

            (decimal, object) scoreMembers = (datetimestamp, model);

            var result = await RedisHelper.ZAddAsync(CacheKey.Human, scoreMembers);

            await RedisHelper.SetAsync(key, model);

            return ResponseOutput.Ok(result);
        }


        /// <summary>
        /// UpdateHumanLoopRiskAsync
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> UpdateHumanLoopRiskAsync(HumanLookTaskUpdate entity)
        {
            string key = $"{CacheKey.Human}{entity.PersonId}";

            var model = await RedisHelper.GetAsync<HumanLoopTaskEntity>(key);

            string currScore = model.PatternTimeStamp.Replace("-", "").Replace(" ", "").Replace(":", "");
            decimal.TryParse(currScore, out decimal datetimestamp);

            model.PatternType = entity.PatternType;
            model.PatternRiskScore = entity.PatternRiskScore;

            //remove redis list model
            await RedisHelper.ZRemRangeByScoreAsync(CacheKey.Human, datetimestamp, datetimestamp);

            (decimal, object) scoreMembers = (datetimestamp, model);
            //update redis list model
            var result = await RedisHelper.ZAddAsync(CacheKey.Human, scoreMembers);
            //udpate redis model data
            await RedisHelper.SetAsync(key, model);

            // update case management risk score 
            await UpdateCaseManagementRiskScoreAsync(model);

            return ResponseOutput.Ok(result);
        }

        /// <summary>
        /// update case management risk score 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCaseManagementRiskScoreAsync(HumanLoopTaskEntity model) {
            UpdataRiskScoreRequest caseManagement = new UpdataRiskScoreRequest()
            {
                CaseId = model.CaseId,
                PatternRiskScore = model.PatternRiskScore ?? 0,
                PatternType = model.PatternType
            };
            //update case management  case data
            await _caseManagementGrpcService.UpdateCaseManagementRiskScoreAsync(caseManagement);

            return true;
        }


    }
}
