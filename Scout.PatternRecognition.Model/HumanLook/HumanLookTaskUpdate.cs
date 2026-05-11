using Scout.PatternRecognition.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Scout.PatternRecognition.Model.HumanLook
{
    /// <summary>
    /// Human Look TaskEntity model
    /// </summary>
    public class HumanLookTaskUpdate
    {
        public string CaseId { get; set; }
        public string PersonId { get; set; }
        public string TaskId { get; set; }
        public string PatternType { get; set; }
        public int? PatternRiskScore { get; set; }
       
    }
}
