using Microsoft.Extensions.Configuration;
using System;

namespace Scout.Common
{
    public class ConfigurationHelper
    {
        public static IConfiguration Configuration;
        public static void Config(IConfiguration configuration)
        {
            Configuration = configuration;
        }
    }
}
