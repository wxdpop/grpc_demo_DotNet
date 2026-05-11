using Scout.PatternRecognition.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternRecognition.Model.Alert
{
    /// <summary>
    /// alert model
    /// </summary>
    public class AlertEntity
    {
        public string CaseId { get; set; }
        public int ConfidenceScore { get; set; }
        public string PersonId { get; set; }
        public string PatternType { get; set; }
        public string EventType { get; set; }
        public int? PatternRiskScore { get; set; }
        public DateTime PatternTimeStamp { get; set; }
        public int Priority { get; set; }
        public int PatternImpact { get; set; }
        /// <summary>
        /// Notification = 0, alert =1
        /// </summary>
        public Notices NotificationOrAlert { get; set; }
    }
}
