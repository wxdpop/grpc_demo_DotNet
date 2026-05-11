using Newtonsoft.Json;
using Scout.CaseManagement.DTO.PatternType;
using Scout.PatternRecognition.Model.PatternRecognition;
using Scout.Common.Output;
using Scout.Common.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternrRecognitionService.PatternTypeService
{
    public class PatternTypeService : IPatternTypeService
    {
        private readonly IRedisCache _redisCache;
        public PatternTypeService(IRedisCache redisCache)
        {
            this._redisCache = redisCache;
        }

        public async Task<IResponseOutput> GetPatternTypesAsync()
        {
            var list = await _redisCache.GetAsync<List<PatternTypeEntity>>(CacheKey.PatternType);

            return ResponseOutput.Ok(list);
        }

        /// <summary>
        /// human look add tag
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> AddPatternTypeAsync(PatternTypeInput input)
        {
            var model = new PatternTypeEntity()
            {
                CreateTime = DateTime.UtcNow,
                PatternType = input.PatternType,
                RiskScore = input.RiskScore,
                PatternId = Guid.NewGuid().ToString().Replace("-",""),
                Priority = 0
            };

            List<PatternTypeEntity> list = new List<PatternTypeEntity>();

            if (_redisCache.Exists(CacheKey.PatternType))
            {
                list = await _redisCache.GetAsync<List<PatternTypeEntity>>(CacheKey.PatternType);
                if (list != null && !list.Any(p => p.PatternType == input.PatternType))
                {
                    list.Add(model);
                }
            }
            else
            {
                list.Add(model);
            }

            var result = await _redisCache.SetAsync(CacheKey.PatternType, JsonConvert.SerializeObject(list));

            return ResponseOutput.Ok(result);
        }


    }
}
