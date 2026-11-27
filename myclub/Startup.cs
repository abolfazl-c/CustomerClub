using myclub.Jobs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.WebEncoders;
using Microsoft.IdentityModel.Tokens;
using myclub.Data;
using myclub.Dependencies;
using myclub.Recaptcha;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using System.Threading.Tasks;
using myclub.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication;

namespace myclub
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
           
            services.AddSingleton<IJobFactory, SingletonJobFactory>();
            services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();

            services.AddSingleton<SendBirthSMSJob>();
            services.AddSingleton(new JobSchedule(jobType: typeof(SendBirthSMSJob), cronExpression:
                "0 0 12 * * ?"
            ));

            services.AddHostedService<QuartzHostedService>();
            services.AddControllersWithViews();
            services.AddDbContext<MyClubContext>(options =>
                    options.UseSqlServer(Configuration.GetConnectionString("MyClubContext")));
            services.AddScoped<PersianCalendar, PersianCalendar>();
            services.AddScoped<AuthenticationDependencies, AuthenticationDependencies>();
            services.AddScoped<ApiDependencies, ApiDependencies>();
            services.AddHttpContextAccessor();
            services.AddTransient<GoogleRecaptcha, GoogleRecaptcha>();
            services.AddTransient<AdminService, AdminService>();
            services.Configure<WebEncoderOptions>(options =>
            {
                options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
            });
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(x =>
                    {
                        
                        x.LoginPath = "/";
                        x.LogoutPath = "/Logout";
                        x.ExpireTimeSpan = TimeSpan.FromDays(1);
                    })
                    .AddJwtBearer(x =>
                    {
                        x.TokenValidationParameters = new TokenValidationParameters()
                        {
                            ValidateIssuer = true,
                            ValidateAudience = false,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = "https://localhost:44305",
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Od4aAac1HsD@c2fGC34A89cs$")),
                            ClockSkew = TimeSpan.FromDays(1),
                            RequireExpirationTime=true,
                        };
                    });
            services.AddScoped<PersianCalendar, PersianCalendar>();
            services.AddAuthorization(options =>
            {
                var defaultAuthorizationPolicyBuilder = new AuthorizationPolicyBuilder(CookieAuthenticationDefaults.AuthenticationScheme, JwtBearerDefaults.AuthenticationScheme);
                defaultAuthorizationPolicyBuilder = defaultAuthorizationPolicyBuilder.RequireAuthenticatedUser();
                options.DefaultPolicy = defaultAuthorizationPolicyBuilder.Build();

                options.AddPolicy("AccessToAdminPanel", policy =>
                    policy.RequireClaim("AccessToAdmin", "true"));
                options.AddPolicy("AccessToAdminPanel", policy =>
                    policy.RequireClaim("Expiration", "False"));
                options.AddPolicy("AccessToCustomerPanel", policy =>
                    policy.RequireClaim("AccessToAdmin", "false"));

                options.AddPolicy("Admin", policy =>
                    policy.RequireClaim("UserType", "B_i_gA_dmi_n"));
                options.AddPolicy("AccountRenewal", policy =>
                    policy.RequireClaim("UserType", "admin"));
            });

            services.AddCors(options =>
            {
                options.AddPolicy("EnableCors", builder =>
                {
                    builder
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()
                        .Build();
                });


            });
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();
            app.UseCors("EnableCors");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
