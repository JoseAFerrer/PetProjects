using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Raven.Client.Documents;
using Raven.Client.Documents.Conventions;
using Raven.Client.Documents.Indexes;
using Raven.Client.Json.Serialization.NewtonsoftJson;
using Raven.Migrations;

namespace Infrastructure.RavenDb;

public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Adds RavenDb as a service. It can be secured through a certificate stored in an S3 bucket or simply have a local
    ///     route configured (default and recommended for development).
    ///     Also, for migrations and indexes, it automatically uses the assembly of the caller. If they are in another
    ///     assembly, it needs to be passed through the parameter.
    /// </summary>
    /// <param name="services">The service collection of the application.</param>
    /// <param name="configuration">Contains the settings for the application and, notably, the S3 configuration if needed.</param>
    /// <param name="autoApplyMigrations"></param>
    /// <param name="configureSerializer"></param>
    /// <param name="getRavenCertFromS3">
    ///     A boolean that controls if the database needs a certificate and, in that case, makes
    ///     the method try to get it from the S3 bucket specified in the configuration.
    /// </param>
    /// <param name="additionalAssemblies">
    ///     Assemblies, other than the calling one, needed to run the migrations and create indexes.
    /// </param>
    /// <param name="collectionSpecification">An action to specify changes in the conventions</param>
    /// <returns></returns>
    public static async Task AddRavenDb(this IServiceCollection services,
        IConfiguration configuration,
        bool autoApplyMigrations = true,
        Action<JsonSerializer>? configureSerializer = null,
        bool getRavenCertFromS3 = false,
        Assembly[]? additionalAssemblies = null,
        Func<Type, string>? collectionSpecification = null)
    {
        var (ravenSettings, cert) = await GetRavenSettings(services, configuration, getRavenCertFromS3);

        var store = new DocumentStore
        {
            Urls = ravenSettings.Urls,
            Database = ravenSettings.DatabaseName,
            Certificate = cert,
            Conventions = services.RavenConventions(configureSerializer, collectionSpecification)
        }.Initialize();


        AddMigrationAutoRunAndCreateIndexes(services, store, autoApplyMigrations, additionalAssemblies);

        services.AddSingleton(store);
    }

    private static async Task<(RavenDatabaseSetting, X509Certificate2?)> GetRavenSettings(IServiceCollection services,
        IConfiguration configuration,
        bool getRavenCertFromS3)
    {
        RavenDatabaseSetting ravenSettings;
        X509Certificate2 cert;

        if (getRavenCertFromS3)
        {
            var s3Client = services.BuildServiceProvider().CreateScope().ServiceProvider.GetService<IAmazonS3>();
            (ravenSettings, cert) = await configuration.GetRavenDbSettingsWithCertInS3(s3Client);
        }
        else
        {
            (ravenSettings, cert) = configuration.GetRavenDbSettings();
        }

        return (ravenSettings, cert);
    }

    private static void AddMigrationAutoRunAndCreateIndexes(this IServiceCollection services,
        IDocumentStore store,
        bool autoApplyMigrations,
        Assembly[]? additionalAssemblies = null)
    {
        var mainAssembly = Assembly.GetEntryAssembly() ?? throw new ApplicationException("Missing entry assembly");
        var relevantAssemblies = additionalAssemblies is null
            ? [mainAssembly]
            : additionalAssemblies.Concat([mainAssembly]).ToList();

        foreach (var assembly in relevantAssemblies) IndexCreation.CreateIndexes(assembly, store);

        services.AddRavenDbSingleInstanceMigrations(new List<Assembly>
        {
            mainAssembly
        }, autoApplyMigrations);
    }

    private static DocumentConventions RavenConventions(this object _,
        Action<JsonSerializer>? configureSerializer,
        Func<Type, string>? specifyCollectionNames)
    {
        var conventions = new DocumentConventions();

        if (configureSerializer != null)
            conventions.Serialization = new NewtonsoftJsonSerializationConventions
            {
                CustomizeJsonDeserializer = configureSerializer,
                CustomizeJsonSerializer = configureSerializer
            };

        if (specifyCollectionNames != null) conventions.FindCollectionName = specifyCollectionNames;
        
        return conventions;
    }

    private static IServiceCollection AddRavenDbSingleInstanceMigrations(this IServiceCollection services,
        IReadOnlyCollection<Assembly> assembliesContainingMigrations,
        bool autoApplyMigrations = true)
    {
        if (autoApplyMigrations) services.AddHostedService<MigrationBackgroundService>();

        services.AddRavenDbMigrations(configure =>
        {
            configure.PreventSimultaneousMigrations = true;
            configure.Assemblies.AddRange(assembliesContainingMigrations);
        });
        return services;
    }
}