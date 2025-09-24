using EmployeeManagement.Configuration;
using EmployeeManagement.Connection;
using EmployeeManagement.Repositories;
using EmployeeManagement.Repositories.EmployeeManagement.Repositories;
using EmployeeManagement.Services.Authentication;
using EmployeeManagement.Services.Caching;
using EmployeeManagement.Services.ChatBot;
using EmployeeManagement.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace EmployeeManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;

            //CORS
            builder.Services.AddCors(options =>
                options.AddPolicy("DevFrontendPolicy", policy =>
                {
                    policy.WithOrigins("http://localhost:3000")
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                })
            );

            //Register MongoDB & Connect Cache(Redis)
            builder.Services.AddSingleton<MongoDBContext>();

            var multiplexer = ConnectionMultiplexer.Connect(configuration["Redis:RedisConnection"]);
            builder.Services.AddSingleton<IConnectionMultiplexer>(multiplexer);
            builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();


            //JWT Authentication
            var jwtSettings = builder.Configuration.GetSection("token");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

            builder.Services.AddSingleton<IJwtService, JwtService>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var token = context.Request.Cookies["token"];
                            if (!string.IsNullOrEmpty(token))
                            {
                                context.Token = token;
                            }

                            return Task.CompletedTask;
                        }
                    };
                    options.Authority = builder.Configuration["token:Issuer"];
                    options.RequireHttpsMetadata = false;
                    options.Audience = builder.Configuration["token:Audience"];
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };
                });

            //Middeware Service
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();

            // Redis Stream
            builder.Services.AddHostedService<RedisStreamService>();

            // AutoMapper
            builder.Services.AddAutoMapper(typeof(MappingConfiguration));

            // MediatR CQRS
            builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

            // SignalR Configuration
            builder.Services.AddSignalR();
            builder.Services.AddScoped<RealTimeHub>();

            //Authorize Policy
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });

            //Swagger Configuration
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            builder.Services.AddControllers();

            //Validation
            builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeCommandValidator>();

            //Gemini Configuration
            builder.Services.Configure<GeminiSetting>(builder.Configuration.GetSection("GoogleGemini"));
            builder.Services.AddScoped<IGeminiService, GeminiService>();
            builder.Services.AddHttpClient<GeminiService>()
                .ConfigureHttpClient((serviceProvider, client) =>
                {
                    var settings = serviceProvider.GetRequiredService<IOptions<GeminiSetting>>().Value;
                    client.BaseAddress = new Uri(settings.ApiUrl);
                });

            builder.Configuration
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.Development.json", optional: false, reloadOnChange: true);

            //-------------------------------------------
            var app = builder.Build();


            app.UseCookiePolicy();
            app.UseCors("DevFrontendPolicy");

            //Middleware
            app.UseMiddleware<JwtMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            //SignalR
            app.MapHub<RealTimeHub>("/hubs/employee");

            //SwaggerUi in Dev environment
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.MapControllers();

            app.Run();
        }
    }
}
