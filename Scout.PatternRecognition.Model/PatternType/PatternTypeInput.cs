using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.CaseManagement.DTO.PatternType
{
    public class PatternTypeInput
    { 
        /// <summary>
        /// Tag 
        /// </summary>
        public string PatternType { get; set; }
       
        /// <summary>
        /// Priority Level
        /// </summary>
        public int Priority { get; set; }
        public int RiskScore { get; set; }
    }
}
