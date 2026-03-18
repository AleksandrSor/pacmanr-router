using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

using Serilog;
using Elastic.CommonSchema.Serilog;

using PacmanR.Router.Service;
using System;

Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(new EcsTextFormatter())
                .CreateBootstrapLogger();

Log.Information("Starting up!");

try
{
    Host.CreateDefaultBuilder(args)
        .ConfigureAppConfiguration((hostingContext, config) =>
        {
            var settingsDir = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location) ?? "",
                "settings");

            if (Directory.Exists(settingsDir))
            {
                foreach (var file in Directory.GetFiles(settingsDir, "*settings.json"))
                {
                    Log.Information("Add additional config file {config}.", Path.Combine(settingsDir, file));

                    config.AddJsonFile(file);
                }
            }
            ;
        })
        .ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder.UseStartup<Startup>();
        })
        .UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services))
        .Build().Run();

    Log.Information("Stopped cleanly");

}
catch (Exception ex)
{
    Log.Fatal(ex, "Host builder error");

    throw;
}
finally
{
    Log.CloseAndFlush();
}
