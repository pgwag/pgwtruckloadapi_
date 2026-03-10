using AutoMapper;
using Lkq.Api.PGWTruckload.Middleware;
using Lkq.Api.PGWTruckload.Model;
using Lkq.Core.PGWTruckload;
using Lkq.Core.PGWTruckload.Interfaces;
using Lkq.Core.PGWTruckload.MappingProfiles;
using Lkq.Core.PGWTruckload.Services;
using Lkq.Core.PGWTruckload.Utilities;
using Lkq.Data.PGWTruckload;
using Lkq.Data.PGWTruckload.Contracts;
using Lkq.Data.PGWTruckload.Interfaces;
using Lkq.Utilities.PGWTruckload;
using Lkq.Utilities.PGWTruckload.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
//using Microsoft.OpenApi.Models;
using System;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Serilog;
using Microsoft.Extensions.Options;

namespace Lkq.Api.PGWTruckload
{
    /// <summary>
    /// Main startup class
    /// </summary>
    public class Startup
    {
        #region CTOR

        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="appEnv"></param>
        public Startup(IConfiguration configuration, IWebHostEnvironment appEnv)
        {
            Configuration = configuration;
            CurrentEnvironment = appEnv;
        }

        #endregion CTOR

        /// <summary>
        /// Configuration
        /// </summary>
        public IConfiguration Configuration { get; }
        private TokenProviderOptionsExtn _tokenoptions;

        /// <summary>
        /// Environment
        /// </summary>
        private IWebHostEnvironment CurrentEnvironment { get; }

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services"></param>
        public void ConfigureServices(IServiceCollection services)
        {
            var settings = new AppSettings();           
            Configuration.GetSection("AppSettings").Bind(settings);
            services.AddSingleton(typeof(AppSettings), settings);
            //var target = CurrentEnvironment.EnvironmentName.ToLower().Contains("local") ? EnvironmentVariableTarget.Process : EnvironmentVariableTarget.Machine;
            var target = EnvironmentVariableTarget.Process;
            // this allows us to omit/override certain things if we are running a unit test in a virtual server
            if (CurrentEnvironment.EnvironmentName != "TEST")
            {
                settings.APPTLConnStr = Environment.GetEnvironmentVariable("APPTLConnStr", target) + string.Empty;
                // TODO: add your own custom database and repositories
                services.AddDbContext<PgwDbContext>(options => options.UseOracle(settings.APPTLConnStr).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
                .EnableSensitiveDataLogging());
                services.AddScoped<IUnitOfWork, UnitOfWork>();
                services.AddScoped<ICustomerRepository, CustomerRepository>();
                services.AddScoped<IOrderRepository, OrderRepository>();
                services.AddScoped<IPackersRepository, PackersRespository>();
                services.AddScoped<IUserRepository, UserRepository>();                
                services.AddScoped<ICustomerEngine, CustomerEngine>();
                services.AddScoped<IOrderEngine, OrderEngine>();                
                services.AddScoped<IUserEngine, UserEngine>();
                services.AddScoped<IPackersEngine, PackersEngine>();
                services.AddScoped<IUserService, UserService>();                
                services.AddScoped<IExportEngine, ExportEngine>();
                services.AddScoped<IExportRepository, ExportRepository>();
                services.AddScoped<IPgwTruckloadApiResponse, PgwTruckloadApiResponse>();
                services.AddScoped<ICSREngine, CSREngine>();
                services.AddScoped<ICacheService, RedisCacheService>();
                services.AddScoped<IValidate, Validate>();
                services.AddScoped<IMailService, MailService>();
                services.AddScoped<IPartsInventoryEngine, PartsInventoryEngine>();
                services.AddScoped<IPartsInventoryRepository, PartsInventoryRepository>();
                services.AddScoped<IConvertDate, ConvertDate>();

                //services.AddScoped<IUserService, UserService>();
                //services.AddScoped<IMapper, Mapper>();
            }
            services.Configure<MailSettings>(Configuration.GetSection("MailSettings"));            
            
            _tokenoptions = new TokenProviderOptionsExtn(settings);
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
                options.TokenValidationParameters = _tokenoptions.ValidationParameters();
                //options.Authority = _tokenoptions.Issuer;
                options.Audience = _tokenoptions.Audience;
            });
            services.AddCors();
            services.AddControllers().AddJsonOptions(options => { options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase; });
            services.AddControllersWithViews();
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //services.AddApiVersioning();
            
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Truckload API",
                    Version = "v1",
                    Description = "TruckLoad API.",

                });
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\"",
                });
                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}
                    }
                });

            });            

            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();            
        }

        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Add the custom middleware
            app.UseMiddleware<UserIdLoggingMiddleware>();
            app.UseSerilogRequestLogging(options => {
                options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms UserId {UserId}";
            });
            
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();
            // SQL logging
            app.Use(async (context, next) =>
            {
                var correlationId = Guid.NewGuid().ToString();
                context.Items["CorrelationId"] = correlationId;
                using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
                {
                    await next();
                }
            });

            app.UseSerilogRequestLogging(options =>
            {
                options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms by {UserName}";
                options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
                {
                    if (httpContext.Items.TryGetValue("CorrelationId", out var correlationId))
                    {
                        diagnosticContext.Set("CorrelationId", correlationId?.ToString());
                    }
                    diagnosticContext.Set("UserName", httpContext.User?.Identity?.Name);
                };
            });
            app.UseRouting();
            app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.UseSimpleTokenProvider(_tokenoptions);
            app.UseForwardedHeaders(new ForwardedHeadersOptions()
            {
                ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor |
                                  Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
            });
            
            //o.RequestMessageIdHeader = ""; 
            // o.UseBodyLogging = true (app.UseLkqSerilogBodyLogging(););            
           // app.AddHealthPage(o =>   
           // {
           //     o.IncludeInSwagger = true;
           //     o.ExcludeFromSerilog = true;
           //     o.UseBuiltInSQL = false;
           // }
           //);
         //   app.MakeSwaggerHome();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                name: "default",
                pattern: "helpers/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(name:"token", pattern:"token", defaults:new { controller= "Token", action= "Index" });
            });

            app.UseSwagger();
            //app.UseSwaggerUI(c =>
            //{
            //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Truckload API");// 

            //    // To serve SwaggerUI at application's root page, set the RoutePrefix property to an empty string.
            //    //c.RoutePrefix = string.Empty;
            //});
           
        }
    }
}