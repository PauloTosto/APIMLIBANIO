using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

//using Microsoft.AspNetCore.Builder;

using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using Microsoft.AspNetCore.Server.Kestrel.Https;
// using System.Security.Cryptography.X509Certificates;
using ApiMLSA2021.Core;
using System.Threading;

/*
ATENÇÂO: LEMBRE-SE DE QUE QUANDO ACESSAR UMA INSTANCIA DO SQL SERVER
ATRAVES DO SERVIÇO WINDOWS DEVE ANTES CONFIGURAR PROTOCOLO DE REDE
siga 
https://technet.microsoft.com/pt-br/library/ms165718(v=sql.105).aspx

run:
netstat -an 
lista todas as portas e listening....
*/
namespace ApiMLSA10
{
    public class Programa
    {
        /*   public static void Main(string[] args)

           {
               var pathToContentRoot = Directory.GetCurrentDirectory();
               bool isService = false;
               if (Debugger.IsAttached || args.Contains("--console"))
               {
                   isService = false;
               }

               if (isService)
               {
                   var pathToExe = Process.GetCurrentProcess().MainModule.FileName;
                   pathToContentRoot = Path.GetDirectoryName(pathToExe);
               }


               var host = new WebHostBuilder()
                         .UseKestrel()
                         .UseContentRoot(pathToContentRoot)
                         .UseUrls("http://*:5000;http://localhost:5001;") //http://192.168.1.2:51010
                         .UseIISIntegration()
                         .UseStartup<Startup>()

                         .Build();




               if (isService)
               {
                  // var 
                   IHostBuilder serv =   // CreateHostBuilder(string[] args) =>
                   Host.CreateDefaultBuilder(args)

                   .UseWindowsService()
                    .ConfigureServices((hostContext, services) =>
                    {
                       services.AddHostedService<Worker>();
                    });
                   serv.Build().Run();




               }
               else
               {

                   host.Run();
               }


               host.Run();

           }
          */

        public static void Main(string[] args)
        {
            var pathToContentRoot = Directory.GetCurrentDirectory();
        //    CriandoUmCertificado.CrieCertificado();

            bool isService = false;
            if (Debugger.IsAttached || args.Contains("--console"))
            {
                isService = false;
            }

            if (isService)
            {
                var pathToExe = Process.GetCurrentProcess().MainModule.FileName;
                pathToContentRoot = Path.GetDirectoryName(pathToExe);
            }

            System.Net.ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            CreateHostBuilder(args).Build().Run();
        }

        
       /* public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });*/
        // Modelo http para versao 5.0
       /* public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
              //  .UseWindowsService()
                .ConfigureWebHostDefaults(webBuilder =>
                {

                    webBuilder.UseKestrel(options=> options.ConfigureEndpoints());
                    webBuilder.UseIIS();
                    webBuilder.ConfigureKestrel( 
                        options =>

                       { options.ListenAnyIP(5002, listenOpt => listenOpt.UseHttps());
                       
                          
                       } //, listenOpt => listenOpt.UseHttps()); }
                    );
                    
                    webBuilder.UseContentRoot(Directory.GetCurrentDirectory());
                  // webBuilder.UseUrls("https://*:5002;https://localhost:5003;");
                    webBuilder.UseIISIntegration();
                    webBuilder.UseStartup<Startup>();

                });
       */
        public static IHostBuilder CreateHostBuilder(string[] args) =>
           Host.CreateDefaultBuilder(args)
               .UseWindowsService()
               .ConfigureServices((hostContext, services) =>
               {
                     services.AddHostedService<MyService>();
                })
               .ConfigureWebHostDefaults(webBuilder =>
               {

                   webBuilder.UseKestrel();
                    // webBuilder.UseContentRoot(pathToContentRoot);
                    //"http://*:5000";http://localhost:5001 //;http://*:5002;
                   webBuilder.UseIISIntegration();
                   webBuilder.UseStartup<Startup>();
                   webBuilder.UseUrls("http://*:5000;http://*:5002;http://*:5001");
               });

        /*
        he negotiated TLS 1.0 is an insecure protocol and is supported for backward compatibility only. 
        The recommended protocol version is TLS 1.2 and later.
         */

        // modelo https seguro
        /*   public static IHostBuilder CreateHostBuilder(string[] args) =>
              Host.CreateDefaultBuilder(args)
                .UseWindowsService()
                 .ConfigureWebHostDefaults(webBuilder =>
                  {
                      webBuilder.UseKestrel(//options =>
                    // { options.ListenAnyIP(5002); } //, listenOpt => listenOpt.UseHttps()); }
                     );
                      // webBuilder.UseSetting("https_port", "8080");
                      /* webBuilder.UseKestrel(options =>
                       {
                           options.ListenAnyIP(5005, listenOptions =>
                               {
                                   listenOptions.UseHttps(httpsOptions =>
                                   {


                                       var localhostCert = CertificateLoader.LoadFromStoreCert(
                                           "localhost", "My", StoreLocation.CurrentUser,
                                           allowInvalid: true);
                                       //443
                                       //  var dominioServidor = CertificateLoader.LoadFromStoreCert(
                                       //    "mlibanio.realetech.net.br", "My", StoreLocation.CurrentUser,
                                       //   allowInvalid: true);
                                       //var exampleCert = CertificateLoader.LoadFromStoreCert(
                                       //  "example.com", "My", StoreLocation.CurrentUser,
                                       // allowInvalid: true);
                                       // var subExampleCert = CertificateLoader.LoadFromStoreCert(
                                       //   "sub.example.com", "My", StoreLocation.CurrentUser,
                                       // allowInvalid: true);
                                       var certs = new Dictionary<string, X509Certificate2>(StringComparer.OrdinalIgnoreCase)
                                              {
                                              { "localhost", localhostCert },
                                     //       { "mlibanio.realetech.net.br", dominioServidor },
                                           // { "sub.example.com", subExampleCert },
                                       };

                                       httpsOptions.ServerCertificateSelector = (connectionContext, name) =>
                                       {
                                           if (name != null && certs.TryGetValue(name, out var cert))
                                           {
                                               return cert;
                                           }

                                           return localhostCert;
                                       };
                                   });
                               }
                                 );


                           options.ListenLocalhost(5002, opts => opts.UseHttps());
                           //options.ListenLocalhost(5002, opts => opts.UseHttps("localHost_aspNet.pfx", "senha"));
                           options.ListenLocalhost(5003, opts => opts.UseHttps());
                           var localhostCert = CertificateLoader.LoadFromStoreCert(
                              "localhost", "My", StoreLocation.CurrentUser,
                               allowInvalid: true);
                       }
                       );*0/
                      webBuilder.UseUrls("http://*:5002;http://localhost:5003;");
                     webBuilder.UseContentRoot(Directory.GetCurrentDirectory());
                      webBuilder.UseIISIntegration();
                      webBuilder.UseStartup<Startup>();


                  });

          */



    }
    public class MyService : IHostedService
    {
        public Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("Service starting...");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine("Service stopping...");
            return Task.CompletedTask;
        }
    }

}

