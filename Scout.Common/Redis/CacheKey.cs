using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scout.Common.Redis
{
    public   class CacheKey
    {
        public static readonly string PatternType = "PatternTypes";
        public static readonly string PatternLibrary = "PatternLibrarys";
        public static readonly string Alert = "Alert:";//person id
        public static readonly string Human = "Humans:";//person id
    }
}
