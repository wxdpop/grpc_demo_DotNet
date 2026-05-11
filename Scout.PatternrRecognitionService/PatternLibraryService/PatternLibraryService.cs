using Newtonsoft.Json;
using Scout.CaseManagement.DTO.PatternLibrary;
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
    public class PatternLibraryService : IPatternLibraryService
    {
        private readonly IRedisCache _redisCache;
        public PatternLibraryService(IRedisCache redisCache)
        {
            this._redisCache = redisCache;
        }

        public async Task<IResponseOutput> GetPatternLibrarysAsync()
        {
            var list = await _redisCache.GetAsync<List<PatternLibraryEntity>>(CacheKey.PatternLibrary);

            return ResponseOutput.Ok(list);
        }

        /// <summary>
        /// human look add tag
        /// </summary>
        /// <returns></returns>
        public async Task<IResponseOutput> AddPatternLibraryAsync(string tagName)
        {
            var model = new PatternLibraryEntity()
            {
                CreateTime = DateTime.UtcNow,
                PatternType = tagName,
                Priority = 0
            };

            List<PatternLibraryEntity> list = new List<PatternLibraryEntity>();

            if (_redisCache.Exists(CacheKey.PatternLibrary))
            {
                list = await _redisCache.GetAsync<List<PatternLibraryEntity>>(CacheKey.PatternLibrary);
                if (list != null && !list.Any(p => p.PatternType == tagName))
                {
                    list.Add(model);
                }
            }
            else
            {
                list.Add(model);
            }

            var result = await _redisCache.SetAsync(CacheKey.PatternLibrary, JsonConvert.SerializeObject(list));

            return ResponseOutput.Ok(result);
        }


    }
}
