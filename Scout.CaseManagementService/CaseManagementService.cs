using BaseDB.Services;
using MongoDB.Bson;
using Scout.CaseManagement.Model;
using Scout.Common;
using System.Linq.Expressions;

namespace Scout.CaseManagementService
{
    public class CaseManagementService : ICaseManagementService
    {
        private readonly MongoDbHelper _DB;
        private static readonly string ColName = "CaseTable";
        public CaseManagementService()
        {
            _DB = new MongoDbHelper();
        }
        private static ApiResult ResponseData = new ApiResult()
        {
            Status = EnumApiStatus.BizError,
            Msg = "fail！",
            Data = null

        };
        /// <summary>
        /// Get Case information according to CaseId or PersonID
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="PersonID"></param>
        /// <returns>PushDataRequestModel对象的json字符串</returns>
        public string GetByPersonIDOrCaseId(string CaseId, string PersonID = "")
        {
            var model = new PushDataRequestModel();
            if (!CaseId.IsNullOrWhiteSpace())
                model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.CaseId == Guid.Parse(CaseId));
            else
                model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.PersonID == PersonID);
            return Newtonsoft.Json.JsonConvert.SerializeObject(model);
        }
        /// <summary>
        /// Updata Case
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="Pattern_Risk_Score">Risk_Score</param>
        /// <param name="Pattern_Type">0:Auto 1:Human in the Loop 2.other</param>
        /// <returns></returns>
        public ApiResult UpdataRiskScoreByCaseId(string CaseId, short Pattern_Risk_Score, string Pattern_Type)
        {
            var model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.CaseId == Guid.Parse(CaseId));
            if (model != null)
            {
                Expression<Func<PushDataRequestModel, bool>> deleteExp = (s => s.CaseId == model.CaseId
               && s.CreateTime == model.CreateTime);
                var deleteResult = _DB.Delete(ColName, deleteExp);
                if (deleteResult.iFlg > 0)
                {
                    model.UpdateTime = DateTime.UtcNow;
                    if (Pattern_Risk_Score > 0)
                        model.Pattern_Risk_Score = Pattern_Risk_Score;
                    // if (Pattern_Type > 0)
                    model.Pattern_Type = Pattern_Type;
                    BsonDocument document = model.ToBsonDocument();
                    document.Remove("_id");
                    var result = _DB.Insert(ColName, document);
                    if (result.iFlg > 0)
                    {
                        ResponseData.Msg = "success!";
                        ResponseData.Status = EnumApiStatus.BizOK;
                    }
                }
            }
            return ResponseData;

        }

        /// <summary>
        /// Get Case information according to CaseId or PersonID
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="PersonID"></param>
        /// <returns>PushDataRequestModel对象的json字符串</returns>
        public PushDataRequestModel GetModelByPersonIDOrCaseId(string CaseId, string PersonID = "")
        {
            var model = new PushDataRequestModel();
            if (!CaseId.IsNullOrWhiteSpace())
                model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.CaseId == Guid.Parse(CaseId));
            else
                model = _DB.GetQueryable<PushDataRequestModel>(ColName).FirstOrDefault(f => f.PersonID == PersonID);
            return model;
        }
        /// <summary>
        /// UpdataCase By AI Engine Request
        /// </summary>
        /// <param name="UpdataModel"></param>
        /// <returns></returns>
        public ApiResult UpdataCaseByAI(PushDataRequestModel UpdataModel)
        {
            var model = GetModelByPersonIDOrCaseId("", UpdataModel.PersonID);
            UpdataModel.personDetails.ForEach(i =>
            {
                if (i.events != null && i.events.Count > 0)
                {
                    var temp = i.events.Where(w => w.eventType == "Exits store")?.FirstOrDefault();
                    if (temp != null)
                    {
                        UpdataModel.CaseState = false;//离店设置Case为关闭状态
                    }
                }
            });
            model.personDetails.AddRange(UpdataModel.personDetails);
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
                    ResponseData.Msg = "success!";
                    ResponseData.Status = EnumApiStatus.BizOK;
                    ResponseData.Data = model;
                }
            }
            return ResponseData;
        }
        /// <summary>
        /// add Case By AI Engine Request
        /// </summary>
        /// <param name="addModel"></param>
        /// <returns></returns>
        public ApiResult AddCaseByAi(PushDataRequestModel addModel)
        {
            if (addModel != null && addModel.personDetails != null)
            {
                addModel.personDetails.ForEach(i =>
                {
                    if (i.events != null && i.events.Count > 0)
                    {
                        var temp = i.events.Where(w => w.eventType == "Exits store")?.FirstOrDefault();
                        if (temp != null)
                        {
                            addModel.CaseState = false;//离店设置Case为关闭状态
                        }
                    }
                });
                addModel.CaseId = Guid.NewGuid();
                addModel.CreateTime = DateTime.UtcNow;// Mongodb储存的是UTC时间
                                                     //转化为BsonDocument是为了方便移除_id
                BsonDocument document = addModel.ToBsonDocument();
                document.Remove("_id");
                var result = _DB.Insert(ColName, document);
                if (result.iFlg > 0)
                {
                    ResponseData.Msg = "success!";
                    ResponseData.Status = EnumApiStatus.BizOK;
                    ResponseData.Data = addModel;
                }
            }
            return ResponseData;
        }
    }
}