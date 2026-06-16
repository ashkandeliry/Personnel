using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Processor.Core.Model;
using HRBoxLibrary.Helper.Middleware;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PersonelManagement.Core.Model.Context;
using PersonelManagementApi.Configurations;
using Service.Api.Configurations;
using Service.Api.Versioning;
using Service.Infrastructure.DAL;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddControllers(config =>
{
    //config.Filters.Add(new AuthorizeAttribute());
    //config.Filters.Add(new ActivityLog());
    var jsonInputFormatter = config.InputFormatters
        .OfType<Microsoft.AspNetCore.Mvc.Formatters.SystemTextJsonInputFormatter>()
        .Single();
    jsonInputFormatter.SupportedMediaTypes.Add("multipart/form-data");

}).AddNewtonsoftJson(z =>
{
    z.SerializerSettings.ContractResolver = new DefaultContractResolver
    {
        NamingStrategy = new CamelCaseNamingStrategy()
    };
    z.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
});

builder.Services.AddEntityFrameworkSqlServer();

builder.Services.AddDbContextPool<PersonnelDbv20Context>((serviceProvider, optionsBuilder) =>
{
    optionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString("Main"));
    optionsBuilder.UseInternalServiceProvider(serviceProvider);
});

#region elasticSearch
var url = builder.Configuration["ElasticSearch:Url"];
var settings = new ElasticsearchClientSettings(new Uri(url))
    .DefaultIndex(builder.Configuration["ElasticSearch:DefaultIndex"])
    .Authentication(new BasicAuthentication("elastic", "changeme"));
var client = new ElasticsearchClient(settings);
builder.Services.AddSingleton(client);
#endregion
if (Environment.UserInteractive)
{
    string? processName = Process.GetCurrentProcess()?.ProcessName;
    if (processName != null && processName != "w3wp" && processName != "iisexpress")
    {
        try
        {
            using (SqlConnection connection = new SqlConnection(builder.Configuration.GetConnectionString("Main")))
            {
                connection.Open(); // تلاش برای باز کردن اتصال
                Console.WriteLine("Database connection successful!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to connect to the database.");
            Console.WriteLine($"Error: {ex.Message}");
            Console.Write("Press Any Key to Continue . . . ");
            Console.ReadLine();
        }
    }

}


#region Localization

builder.Services.AddLocalization(options => options.ResourcesPath = "");
builder.Services.Configure<RequestLocalizationOptions>(
    options =>
    {
        var supportedCultures = new List<CultureInfo>
        {
                        new CultureInfo("fa-IR"),
                        new CultureInfo("en-US"),

        };
        options.DefaultRequestCulture = new RequestCulture(culture: "fa-IR", uiCulture: "fa-IR");
        options.SupportedCultures = supportedCultures;
        options.SupportedUICultures = supportedCultures;
    }
);

#endregion



#region Settings

builder.Services.Configure<CorePagingSettings>(builder.Configuration.GetSection(nameof(CorePagingSettings)));
builder.Services.Configure<CoreSiteSettings>(builder.Configuration.GetSection(nameof(CoreSiteSettings)));
builder.Services.Configure<AthenticationServiceSettings>(builder.Configuration.GetSection(nameof(AthenticationServiceSettings)));
builder.Services.Configure<AttachmentServiceSettings>(builder.Configuration.GetSection(nameof(AttachmentServiceSettings)));
builder.Services.Configure<GetWayServiceSettings>(builder.Configuration.GetSection(nameof(GetWayServiceSettings)));
builder.Services.Configure<DnnServiceSettings>(builder.Configuration.GetSection(nameof(DnnServiceSettings)));
#endregion

#region API Versioning

builder.Services.AddApiVersioning(opt =>
                                    {
                                        opt.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
                                        opt.AssumeDefaultVersionWhenUnspecified = true;
                                        opt.ReportApiVersions = true;
                                        opt.ApiVersionReader = ApiVersionReader.Combine(new UrlSegmentApiVersionReader(),
                                                                                        new HeaderApiVersionReader("x-api-version"),
                                                                                        new MediaTypeApiVersionReader("x-api-version"));
                                    });

#endregion


#region Connection String
builder.Services.AddEntityFrameworkSqlServer();
builder.Services.AddDbContextPool<PersonnelDbv20Context>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("Main")));
System.Environment.SetEnvironmentVariable("Conn", builder.Configuration.GetConnectionString("Main"));
#endregion

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region Enable Cors

builder.Services.AddCors();

#endregion


#region Dependency Injection

builder.Services.AddIocConfig();


#endregion



#region Swagger

builder.Services.AddSwaggerGen(swagger =>
{
    swagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = " Personnel API's",
        Description =
            $"DDD Architecture API's for integration with UI \r\n\r\n � Copyright {DateTime.Now.Year} AD. All rights reserved."
    });

    swagger.ResolveConflictingActions(a => a.First());
    swagger.OperationFilter<RemoveVersionFromParameterv>();
    swagger.DocumentFilter<ReplaceVersionWithExactValueInPath>();

    #region Enable Authorization using Swagger (JWT)

    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description =
            "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\"",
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
                        new string[] { }
                    }
                });

    #endregion
});

#endregion

#region Swagger Json property Support

builder.Services.AddSwaggerGenNewtonsoftSupport();

#endregion


#region JWT
var config = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false)
        .Build();

CoreSiteSettings _siteSetting = new CoreSiteSettings();
config.GetSection("CoreSiteSettings").Bind(_siteSetting);

//var _siteSetting = builder.Configuration.GetSection(nameof(CoreSiteSettings));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidAudience = _siteSetting.Jwt.Issuer,
            ValidIssuer = _siteSetting.Jwt.Issuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_siteSetting.Jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                DefaultContractResolver contractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                };
                //var apiStatusCode = ApiResultStatusCode.UnAuthorized;
                //var result = new ApiResult(false, apiStatusCode, message: "عدم احراز هویت");
                //var json = JsonConvert.SerializeObject(result, new JsonSerializerSettings
                //{
                //    ContractResolver = contractResolver,
                //    Formatting = Formatting.Indented
                //});
                //await context.Response.WriteAsync(json);
            }
        };
    });

#endregion

#region Automapper

//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


// Register Mapster
builder.Services.AddMapster();

TypeAdapterConfig.GlobalSettings.Scan(typeof(MappingProfile).Assembly);



// Configure Mapster
//MapsterConfig.Configure();
//public static class MapsterConfig
//{
//    public static void Configure()
//    {
//        // Configure Product to ProductDto mapping
//        TypeAdapterConfig<Product, ProductDto>.NewConfig()

//            .Map(dest => dest.Id, src => src.Id)

//            .Map(dest => dest.Name, src => src.Name)

//            .Map(dest => dest.ReleaseDate, src => src.ReleaseDate.ToString("yyyy-MM-dd"))

//            // direct list mapping
//            .Map(dest => dest.Tags, src => src.Tags)

//            // nested objects mapping
//            .Map(dest => dest.Reviews, src => src.Reviews.Adapt<List<ReviewDto>>())

//            .Map(dest => dest.Price, src => src.Price);

//        // Configure Review to ReviewDto mapping
//        TypeAdapterConfig<Review, ReviewDto>.NewConfig()

//            .Map(dest => dest.ReviewerName, src => src.ReviewerName)

//            .Map(dest => dest.Content, src => src.Content);

//        // Any other mappings
//    }
//}


#endregion
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();

var connectionString = builder.Configuration.GetConnectionString("Main");
if (!string.IsNullOrWhiteSpace(connectionString))
    DbUpdater.DbUpServiceRunner(connectionString);


app.UseCors("AllowAll");
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
app.UseStaticFiles();
app.UseLanguageMiddleware();
app.UseExceptionHandlingMiddleware();
//}

//app.UseAuthorization();


app.MapControllers();

//app.Use(

//    async (context, next) =>
//    {
//        context.Request.Headers.Add("Test", "Test");
//        await next();_
//    }
//    );

app.Run();
