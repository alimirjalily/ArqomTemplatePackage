using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Arqom.EndPoints.Web.Extensions.ModelBinding;
using Arqom.Extensions.DependencyInjection;
using Arqom.Infra.Data.Sql.Commands.Interceptors;
using ArqomTemplate.Infra.Data.Sql.Commands.Common;
using ArqomTemplate.Infra.Data.Sql.Queries.Common;

namespace ArqomTemplate.Endpoints.API.Extentions;

public static class HostingExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;

        //Arqom
        builder.Services.AddArqomApiCore("Arqom", "ArqomTemplate");

        //microsoft
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen();

        //Arqom
        builder.Services.AddArqomWebUserInfoService(configuration, "WebUserInfo", true);

        //Arqom
        builder.Services.AddArqomParrotTranslator(configuration, "ParrotTranslator");

        //Arqom
        //builder.Services.AddSoftwarePartDetector(configuration, "SoftwarePart");

        //Arqom
        builder.Services.AddNonValidatingValidator();

        //Arqom
        builder.Services.AddArqomMicrosoftSerializer();

        //Arqom
        builder.Services.AddArqomAutoMapperProfiles(configuration, "AutoMapper");

        //Arqom
        builder.Services.AddArqomInMemoryCaching();
        //builder.Services.AddArqomSqlDistributedCache(configuration, "SqlDistributedCache");

        //CommandDbContext
        builder.Services.AddDbContext<DbContextNameCommandDbContext>(c => c.UseSqlServer(configuration.GetConnectionString("CommandDb_ConnectionString"))
            .AddInterceptors(new SetPersianYeKeInterceptor(), new AddAuditDataInterceptor()));

        //QueryDbContext
        builder.Services.AddDbContext<DbContextNameQueryDbContext>(c => c.UseSqlServer(configuration.GetConnectionString("QueryDb_ConnectionString")));

        //PollingPublisher
        builder.Services.AddArqomPollingPublisherDalSql(configuration, "PollingPublisherSqlStore");
        //builder.Services.AddArqomPollingPublisher(configuration, "PollingPublisher");

        //MessageInbox
        builder.Services.AddArqomMessageInboxDalSql(configuration, "MessageInboxSqlStore");
        //builder.Services.AddArqomMessageInbox(configuration, "MessageInbox");

        //builder.Services.AddArqomRabbitMqMessageBus(configuration, "RabbitMq");

        //builder.Services.AddArqomTraceJeager(configuration, "OpenTeletmetry");
        
        //API Documentation
        builder.Services.AddArqomScalar(builder.Configuration, "Scalar");




        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        //Arqom
        app.UseArqomApiExceptionHandler();

        //Serilog
        app.UseSerilogRequestLogging();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseArqomScalar();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseStatusCodePages();

        app.UseCors(delegate (CorsPolicyBuilder builder)
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyHeader();
            builder.AllowAnyMethod();
        });

        app.UseHttpsRedirection();

        //app.Services.ReceiveEventFromRabbitMqMessageBus(new KeyValuePair<string, string>("MiniAggregateName", "AggregateNameCreated"));

        //var useIdentityServer = app.UseIdentityServer("OAuth");

        var controllerBuilder = app.MapControllers();

        //if (useIdentityServer)
        //    controllerBuilder.RequireAuthorization();

        //app.Services.GetService<SoftwarePartDetectorService>()?.Run();

        return app;
    }
}