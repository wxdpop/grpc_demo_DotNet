using Microsoft.Extensions.DependencyInjection;
//using Microsoft.OpenApi.Models;
using System;
using System.IO;
using System.Linq;

namespace Scout.Common
{
    public static class IServiceCollectionExtensions
    {
        public static void AddSwaggerService(this IServiceCollection services, Action<FzSwaggerOptions> optionsConfigure)
        {
            if (optionsConfigure == null) throw new ArgumentNullException(nameof(optionsConfigure));

            services.Configure(optionsConfigure);

            var options = new FzSwaggerOptions();
            optionsConfigure.Invoke(options);

            if (options.IsEnabled)
            {
                //services.AddSwaggerGen(c =>
                //{
                //    c.SwaggerDoc("v1", new OpenApiInfo() { Title = options.Name, Version = "v1" });

                //    if (options.IsAuth)
                //        c.ApplyBearerAuthorication();

                //    c.DocumentFilter<HiddenApiFilter>();
                //    c.OperationFilter<ParameterConvertFilter>();
                //    foreach (var name in Directory.GetFiles(AppContext.BaseDirectory, "*.xml",
                //      SearchOption.AllDirectories))
                //    {
                //        c.IncludeXmlComments(name, includeControllerXmlComments: true);
                //    }
                //    c.OrderActionsBy((apiDesc) => $"{apiDesc.ActionDescriptor.RouteValues["controller"]}_{apiDesc.HttpMethod}");

                //    c.ResolveConflictingActions(rfa => rfa.First());
                //});
            }

        }
    }
}
