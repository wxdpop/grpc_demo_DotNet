using BaseDB.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using Scout.CaseManagement.Model;
using Scout.CaseManagementApi.GrpcRequest;
using Scout.CaseManagementService;
using Scout.Common;
using System.Linq;
using System.Linq.Expressions;

namespace Scout.CaseManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestFromAIController : ControllerBase
    {
        private readonly MongoDbHelper _DB;
        private static readonly string ColName = "CaseTable";
        private readonly ICaseManagementService _caseManagementService;
        private static ApiResult Data = new ApiResult()
        {
            Status = EnumApiStatus.BizError,
            Msg = "fail！",
            Data = null

        };
        private static JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            Formatting = Formatting.Indented
            //, DateFormatString = "yyyy-MM-dd HH:mm:ss"
        };
        public RequestFromAIController(ICaseManagementService caseManagementService)
        {
            _DB = new MongoDbHelper();
            _caseManagementService = caseManagementService;
        }

        /// <summary>
        /// Receive push data from AI Engine
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("PushData")]

        public async Task<ApiResult> PushData(PushDataRequestModel request)
        {
            var model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.PersonID == request.PersonID);
            if (model != null)
            {
                request.personDetails.ForEach(i =>
                {
                    if (i.events != null && i.events.Count > 0)
                    {
                        var temp = i.events.Where(w => w.eventType == "Exits store")?.FirstOrDefault();
                        if (temp != null)
                        {
                            request.CaseState = false;//离店设置Case为关闭状态
                        }
                    }
                });
                model.personDetails.AddRange(request.personDetails);
                Expression<Func<PushDataRequestModel, bool>> deleteExp = (s => s.CaseId == model.CaseId
                && s.PersonID == model.PersonID && s.CreateTime == model.CreateTime);
                var deleteResult = _DB.Delete(ColName, deleteExp);
                if (deleteResult.iFlg > 0)
                {
                    model.UpdateTime = DateTime.UtcNow;
                    BsonDocument document = model.ToBsonDocument();
                    document.Remove("_id");
                    var result = _DB.Insert(ColName, document);
                    if (result.iFlg > 0)
                    {
                        Data.Msg = "success!";
                        Data.Status = EnumApiStatus.BizOK;
                    }
                }

                new GrpcRequest.PostCase().PostCaseChange(Newtonsoft.Json.JsonConvert.SerializeObject(model));

                //Expression<Func<PushDataRequestModel, bool>> exp = (s => s.CaseId == request.CaseId 
                //&& s.PersonID == request.PersonID);
                //var upResult = _DB.Update(ColName, exp, update, false);
                //if (upResult.iFlg > 0)
                //{
                //    Data.Msg = "success!";
                //    Data.Status = EnumApiStatus.BizOK;
                //}
            }
            else
            {
                if (request != null && request.personDetails != null)
                {
                    request.personDetails.ForEach(i =>
                    {
                        if (i.events != null && i.events.Count > 0)
                        {
                            var temp = i.events.Where(w => w.eventType == "Exits store")?.FirstOrDefault();
                            if (temp != null)
                            {
                                request.CaseState = false;//离店设置Case为关闭状态
                            }
                        }
                    });
                    request.CaseId = Guid.NewGuid();
                    request.CreateTime = DateTime.UtcNow;// Mongodb储存的是UTC时间
                    //转化为BsonDocument是为了方便移除_id
                    BsonDocument document = request.ToBsonDocument();
                    document.Remove("_id");
                    var result = _DB.Insert(ColName, document);
                    if (result.iFlg > 0)
                    {
                        Data.Msg = "success!";
                        Data.Status = EnumApiStatus.BizOK;
                    }

                    new GrpcRequest.PostCase().PostCaseChange(Newtonsoft.Json.JsonConvert.SerializeObject(request));

                }
            }

            return Data;
        }


    }
}
