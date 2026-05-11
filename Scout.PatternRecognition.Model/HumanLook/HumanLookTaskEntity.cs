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
    public class HumanLoopTaskEntity
    {
        public string CaseId { get; set; }
        public string PersonId { get; set; }
        public string TaskId { get; set; }
        public string PatternType { get; set; }
        public int ConfidenceScoure { get; set; }

        public int? PatternRiskScore { get; set; }
        public string PatternTimeStamp { get; set; }
        public int Priority { get; set; }
        /// <summary>
        /// true closed , false open
        /// </summary>
        [JsonIgnore]
        public bool TaskClose { get; set; }
    
        /// <summary>
        /// Notification = 0, alert =1
        /// </summary>
        public Notices NotificationOrAlert { get; set; }
    }
}
