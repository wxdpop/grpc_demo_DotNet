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

namespace Scout.PatternrRecognitionService.PatternLibraryService
{
    public class AlertService : IAlertService
    {
        private readonly IRedisCache _redisCache;
        public AlertService(IRedisCache redisCache)
        {
            this._redisCache = redisCache;
        }

        public async Task<IResponseOutput> GetAlertsAsync()
        {
            //  var list = await RedisHelper.ZRangeAsync<List<AlertEntity>>(CacheKey.Alert, 0, -1);
            var list = await RedisHelper.ZRangeAsync<AlertEntity>(CacheKey.Alert, 0, -1);

            return ResponseOutput.Ok(list);
        }

        /// <summary>
        /// add alert
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> AddAlertAsync(AlertEntity entity)
        {
            List<AlertEntity> list = new List<AlertEntity>();
            string key = $"{CacheKey.Alert}{entity.PersonId}";

            decimal.TryParse(entity.PatternTimeStamp.Ticks.ToString(), out decimal datetimestamp);

            (decimal, object) scoreMembers = (datetimestamp, entity);

            var result = await RedisHelper.ZAddAsync(CacheKey.Alert, scoreMembers);

            return ResponseOutput.Ok(result);
        }
    }
}
