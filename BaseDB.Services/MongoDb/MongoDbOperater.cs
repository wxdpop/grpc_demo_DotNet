using BaseDB.Services;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CaseManagement.BaseDB
{
    internal class MongoDbOperater
    {

        public void Fun()
        {
            /*
             * 所有的动作基于BsonDocument操作就对了
             */

            //数据库连接，格式为mongodb://账号:密码@服务器地址:端口/数据库名
            string conStrMdb = "mongodb://test:test@192.168.1.1:8888/test";
            MongoDbHelper mgDbHelper = new MongoDbHelper();
            var db = MongoDbHelper._dataBase;
            string colName = "person_index";

            //查询，在这之前是没有数据的，自然也就查不出来数据，我们可以先给它插入一条数据
            var cc = db.GetCollection<person_index>(colName);
            var ccList = cc.Find(new BsonDocument()).ToList();
            Console.WriteLine($"【当前集合{colName}数据量】>>>【{ccList.Count}】>>>{DateTime.Now}");
            //建议以模型的方式插入数据，这样子字段类型是可控的
            person_index personIndex = new person_index
            {
               // _id系统会自动生成，不要赋值，插入之前移除掉，该字段用于接收模型用
                //_id = null,
                //这里使用Id_避免使用Id可能会与系统的起冲突
                Id_ = 1,
                FullName = "测试名称",
             //mongodb存储的时间是UTC，会跟我们的本地时间相差8个小时。因此这边需要特殊处理一下时间
                CreateTime = DateTime.Now.AddHours(8)
            };
            //转化为BsonDocument是为了方便移除_id
            BsonDocument document = personIndex.ToBsonDocument();
            document.Remove("_id");
            var result = mgDbHelper.Insert(colName, document);
            Console.WriteLine($"【插入】>>>【{result.iFlg}】>>>{DateTime.Now}");

            //现在我们再查询试下，这里可以添加查询条件
            BsonDocument document1 = new BsonDocument();
            document1.Add("Id_", personIndex.Id_);
            document1.Add("FullName", personIndex.FullName);
            var cc1List = cc.Find(document1).ToList();
            for (int i = 0; i < cc1List.Count; i++)
            {
                Console.WriteLine(cc1List[i].ToJson());
            }

            //更新，使用表达式树，实现更新逻辑，注意类型一定要跟字段对应上
            UpdateDocument update = new UpdateDocument("$set", new BsonDocument() { { "CreateTime", DateTime.Now } });
            Expression<Func<person_index, bool>> exp = (s => s.Id_ == personIndex.Id_ && s.FullName == personIndex.FullName);
            var upResult = mgDbHelper.Update(colName, exp, update, false);
            Console.WriteLine($"【更新】>>>【{upResult.iFlg}】>>>{DateTime.Now}");

            //删除操作的话就不演示了，慎用！
            Expression<Func<person_index, bool>> deleteExp = (s => s.Id_ == personIndex.Id_ && s.FullName == personIndex.FullName && s.CreateTime == personIndex.CreateTime);
            //由于我们更新了日期，这里的删除操作应该是不会生效的
            var deleteResult = mgDbHelper.Delete(colName, deleteExp);
            Console.WriteLine($"【删除】>>>【{deleteResult.iFlg}】>>>{DateTime.Now}");
        }

        /// <summary>
        /// 测试模型
        /// </summary>
        private class person_index
        {
            /// <summary>
            /// 系统自带_id
            /// </summary>
            public object _id { get; set; }
            /// <summary>
            /// 自增长id
            /// </summary>
            public long Id_ { get; set; }

            /// <summary>
            /// 全称
            /// </summary>
            public string FullName { get; set; }

            /// <summary>
            /// 创建时间
            /// </summary>
            [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
            public DateTime CreateTime { get; set; }
        }
    
    }
}
