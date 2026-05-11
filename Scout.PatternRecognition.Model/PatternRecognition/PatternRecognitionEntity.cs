using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternRecognition.Model.PatternRecognition
{
    public class PatternRecognitionEntity
    {
        /// <summary>
        /// case id
        /// </summary>
        public string CaseID { get; set; }
        /// <summary>
        /// case name
        /// </summary>
        public string CaseName { get; set; }
        /// <summary>
        /// task id
        /// </summary>
        public string TaskID { get;set; }
        /// <summary>
        /// assessment pattern type
        /// </summary>
        public string PatternType { get;set; }
        /// <summary>
        /// 
        /// </summary>
        public string PatternRiskScore { get;set; }
        /// <summary>
        /// assessment date time
        /// </summary>
        public string PatternTimeStamp { get;set; }
        /// <summary>
        /// assessment Priority level
        /// </summary>
        public string PatternPriority { get;set; }
        public string PatternImpact { get;set; }
        /// <summary>
        /// human is assessmentStatus
        /// </summary>
        public bool AssessmentStatus { get;set; }
        public DateTime CreateTime { get; set; }
    }
}
