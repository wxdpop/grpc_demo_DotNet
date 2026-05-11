using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Scout.Common
{
    public static class IApplicationBuilderExtensions
    {
        public static void UseFzSwagger(this IApplicationBuilder app)
        {
            //var configuration = app.ApplicationServices.GetService<IConfiguration>();
            //var swaggerOption = configuration.GetSection("SwaggerOptions").Get<FzSwaggerOptions>();
            //if (swaggerOption == null) return;

            //if (swaggerOption.IsEnabled)
            //{
            //    app.UseSwagger();

            //    app.UseSwaggerUI(c =>
            //    {
            //        c.SwaggerEndpoint(swaggerOption.Endpoint, swaggerOption.Name);
            //        c.RoutePrefix = swaggerOption.RoutePrefix;                    
            //    });
            //}
        }
    }
}
