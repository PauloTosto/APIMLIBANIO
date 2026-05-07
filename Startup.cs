using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.Logging;


using ApiMLSA10.Repository;
using ApiMLSA10.RepositoryEspecial;
using ApiMLSA10.RepositoryApiTrabalhador;
using ApiMLSA10.RepositoryApiProducaoCacau;
using ApiMLSA10.RepositoryApiFolhaClt;
using ApiMLSA10.Configuration;
using ApiMLSA10.RepositoryGerencialSintetico;
using ApiMLSA10.RepositoryPlantas;
using ApiMLSA10.RepositoryTimac;
using ApiMLSA10.RepositoryLinhasTempo;
using ApiMLSA10.RepositoryGeoLocation;
using ApiMLSA10.RepositoryComparaSafra;
using ApiMLSA2021.RepositoryPrevisaoSafra;
using Newtonsoft.Json;

using ApiMLSA10.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using ApiMLSA2021;
using Microsoft.IdentityModel.Tokens;

//using ClassLibrary_NetStandard;

namespace ApiMLSA10
{
    public class Startup
    {
        public Startup(IWebHostEnvironment env)
        {
            var builder = new ConfigurationBuilder()
               .SetBasePath(env.ContentRootPath)
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
               .AddEnvironmentVariables();
            Configuration = builder.Build();
            
        }

        readonly string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        /*        public Startup(IWebHostEnvironment env)
                {
                    // Escrever no arquivo \\pttest.txt o nome do path onde está o executável 
                    // ABANDONEI - Isto foi feito para depurar alguns problemas nos command sql server
                   //  string lines = env.ContentRootPath + "\r\n";

                    // Write the string to a file.


                    var builder = new ConfigurationBuilder()
                        .SetBasePath(env.ContentRootPath)
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                        .AddEnvironmentVariables();
                    Configuration = builder.Build();
                }*/

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {

            // Add framework services.

            //services.AddMvc(option => option.EnableEndpointRouting = false);
            //services.AddOptions();


            //  MvcOptions.EnableEndpointRouting = false;
            // midleware de compressão
            // services.AddControllers();

           services.AddRazorPages(); // incluido para ler as pages

            services.AddControllers();

            services.Configure<GzipCompressionProviderOptions>(
             options => options.Level = CompressionLevel.Optimal);
            services.AddResponseCompression(options =>
            {
                options.Providers.Add<GzipCompressionProvider>();
            });
            
            services.AddOptions();
            services.Configure<ConnectionStrings>(Configuration.GetSection("ConnectionStrings"));
            services.AddSingleton<IDBOperationMLSA, DBOperationMLSA>();
            services.AddSingleton<IDBEspecialTrabalhista, DBEspecialTrabalhista>();
            services.AddSingleton<IApiTrabalhista, ApiTrabalhista>();
            services.AddSingleton<IApiProducaoCacau, ApiProducaoCacau>();
            services.AddSingleton<IApiFolhaClt, ApiFolhaClt>();
            services.AddSingleton<IApiGerencialSintetico, ApiGerencialSintetico>();
            services.AddSingleton<IDBPlantas, DBPlantas>();
            services.AddSingleton<IDBTimac, DBTimac>();
            services.AddSingleton<ILinhaTempo, LinhaTempo>();
            services.AddSingleton<IGeoLocation, GeoLocation>();
            services.AddSingleton<IDBComparaSafra, DBComparaSafra>();
            services.AddSingleton<IPrevisaoSafra, PrevisaoSafra>();

            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });
            
           services.AddControllers().AddNewtonsoftJson(x => x.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
          //  services.AddHostedService<Worker>();

            // Authenticação
            
            
            // services.AddCors();
            services.AddControllers();

            /*var key = Encoding.ASCII.GetBytes(Settings.Secret);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });
            */
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
              //  app.UseDeveloperExceptionPage();
                app.UseHsts(); 
            
            
            }
            

           

           
            //    app.UsePreflightRequestHandler();



            app.UseStaticFiles();

          //  app.UseHttpsRedirection(); // novo

            app.UseRouting();


          

        /*    if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
        */
           // app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());

            app.UseAuthentication();
            

            
            



            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
               
               endpoints.MapRazorPages(); // incluido para ler as pages
            });
            app.UseResponseCompression();

        }
    }
}
