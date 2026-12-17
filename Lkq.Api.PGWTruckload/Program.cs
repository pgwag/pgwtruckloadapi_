using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.AspNetCore;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Configuration;

namespace Lkq.Api.PGWTruckload
{
    /// <summary>
    /// Main program routine
    /// </summary>
    public class Program
    {

        /// <summary>
        /// Main Entry Point
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>

        public static void Main(string[] args)
        {
            
            CreateHostBuilder(args).Build().Run();
        }
       

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
             .UseSerilog((context, services, configuration) =>
             {
                 configuration.ReadFrom.Configuration(context.Configuration)
                            .Enrich.FromLogContext()
                            .WriteTo.Console();

             })
             .ConfigureAppConfiguration((hostContext, config) =>
             {
                 var env = hostContext.HostingEnvironment;

                 config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);                    
             })
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup<Startup>();
            });

       

    }
}
