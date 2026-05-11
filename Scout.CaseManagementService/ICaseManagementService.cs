using Scout.CaseManagement.Model;
using Scout.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.CaseManagementService
{
    public interface ICaseManagementService
    {
        /// <summary>
        /// Get Case information according to CaseId or PersonID
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="PersonID"></param>
        /// <returns></returns>
        string GetByPersonIDOrCaseId(string CaseId, string PersonID = "");
        /// <summary>
        /// Updata Case
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="Pattern_Risk_Score">Risk_Score</param>
        /// <param name="Pattern_Type">0:Auto 1:Human in the Loop 2.other</param>
        /// <returns></returns>
        ApiResult UpdataRiskScoreByCaseId(string CaseId, short Pattern_Risk_Score, string Pattern_Type);

        /// <summary>
        /// Get Case information according to CaseId or PersonID
        /// </summary>
        /// <param name="CaseId"></param>
        /// <param name="PersonID"></param>
        /// <returns>PushDataRequestModel对象的json字符串</returns>
        PushDataRequestModel GetModelByPersonIDOrCaseId(string CaseId, string PersonID = "");
        /// <summary>
        /// UpdataCase By AI Engine Request
        /// </summary>
        /// <param name="UpdataModel"></param>
        /// <returns></returns>
        ApiResult UpdataCaseByAI(PushDataRequestModel UpdataModel);
        /// <summary>
        /// add Case By AI Engine Request
        /// </summary>
        /// <param name="addModel"></param>
        /// <returns></returns>
        ApiResult AddCaseByAi(PushDataRequestModel addModel);
    }
}
