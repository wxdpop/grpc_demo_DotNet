using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public class FzSwaggerOptions
    {
        public bool IsEnabled { get; set; }
        public bool IsAuth { get; set; }
        public string Endpoint { get; set; } = "/swagger/v1/swagger.json";
        public string Name { get; set; }
        public string RoutePrefix { get; set; }
    }
}
