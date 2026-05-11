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
    public class HumanLookTaskInput
    {
        public Guid CaseId { get; set; }
        public string PersonId { get; set; } 
        public string PatternType { get; set; }
        public string ConfidenceScore { get; set; }

        public int? PatternRiskScore { get; set; }
        public DateTime PatternTimeStamp { get; set; }
        public int Priority { get; set; } 
        /// <summary>
        /// Notification = 0, alert =1
        /// </summary>
        public Notices NotificationOrAlert { get; set; }
    }
}
