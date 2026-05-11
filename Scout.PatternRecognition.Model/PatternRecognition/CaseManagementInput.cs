using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.PatternRecognition.Model.PatternRecognition
{
    public class CaseManagementInput
    {
        public string PersonID { get; set; }
        public string CaseID { get; set; }
        public PersonDetails PersonDetails { get; set; }
    }

    public class PersonDetails
    {
        public DateTime timestamp { get; set; }

     //   public PersonBox PersonBox { get; set; }
        public Events Events { get; set; }


    }
    //public class PersonBox
    //{
    //    public int x1 { get; set; }
    //    public int y1 { get; set; }
    //    public int x2 { get; set; }
    //    public int y2 { get; set; }

    //}

    public class Events
    {
        public string Id { get; set; }
        public string EventType { get; set; }
        public string CameraId { get; set; }
        public string CameraLocation { get; set; }
    }

}
