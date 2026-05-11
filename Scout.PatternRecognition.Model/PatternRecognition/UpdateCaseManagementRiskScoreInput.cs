using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternRecognition.Model.PatternRecognition
{
    /// <summary>
    ///  Update CaseManagement Risk Score model
    /// </summary>
    public class UpdateCaseManagementRiskScoreInput
    {
        /// <summary>
        /// case id
        /// </summary>
        public string CaseId { get; set; }
        /// <summary>
        /// task id
        /// </summary>
        public string TaskId { get; set; }
        /// <summary>
        /// pattern type
        /// </summary>
        public string PatternType { get; set; }
        /// <summary>
        /// pattern risk score
        /// </summary>
        public int? PatternRiskScore { get; set; }
    }
}
