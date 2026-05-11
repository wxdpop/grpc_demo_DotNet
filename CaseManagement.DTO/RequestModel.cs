using MongoDB.Bson.Serialization.Attributes;

namespace Scout.CaseManagement.Model
{
    public class PushDataRequestModel
    {
        /// <summary>
        /// 系统自带_id
        /// </summary>
        public object _id { get; set; } = "";
        public Guid CaseId { get; set; }
        /// <summary>
        /// In store status, true : in-store, false : Exits store
        /// </summary>
        public bool CaseState { get; set; } = true;
        public string PersonID { get; set; }
        public List<personDetailsModel> personDetails { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 0:Auto 1:Human in the Loop 2:other
        /// </summary>
        public string Pattern_Type { get; set; } = "";
        /// <summary>
        /// Risk_Score
        /// </summary>
        public short Pattern_Risk_Score { get; set; }

    }
    public class personDetailsModel
    {
        public DateTime? timestamp { get; set; }
      //  public personBoxModel personBox { get; set; }
        public List<eventsModel> events { get; set; }
    }
    //public class personBoxModel
    //{
    //    public int x1 { get; set; }
    //    public int y1 { get; set; }
    //    public int x2 { get; set; }
    //    public int y2 { get; set; }
    //}
    public class eventsModel
    {
        public string Id { get; set; }
        public string eventType { get; set; }
        public string cameraId { get; set; }
        public string cameraLocation { get; set; }
    }
}
