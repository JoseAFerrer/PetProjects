using System.Security.Cryptography.X509Certificates;
using Amazon.S3;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.RavenDb;

public static class ConfigurationExtensions
{
    public static (RavenDatabaseSetting, X509Certificate2?) GetRavenDbSettings(this IConfiguration configuration, string? sectionName = null)
    {
        var ravenSettings = new RavenDatabaseSetting();
        configuration.Bind(sectionName ?? nameof(RavenDatabaseSetting), ravenSettings);

        X509Certificate2? certificate;
        if (!string.IsNullOrWhiteSpace(ravenSettings.Thumbprint))
            certificate = LoadByThumbprint(ravenSettings.Thumbprint);
        else
            certificate = !string.IsNullOrEmpty(ravenSettings.CertPath)
                ? new X509Certificate2(ravenSettings.CertPath, ravenSettings.CertPass)
                : null;

        return (ravenSettings, certificate);
    }

    public static async Task<(RavenDatabaseSetting, X509Certificate2?)> GetRavenDbSettingsWithCertInS3(this IConfiguration configuration,
        IAmazonS3 client)
    {
        const string certLocalPath = "Resources/raven-cert.pfx";
        var ravenSettings = new RavenDatabaseSetting();
        configuration.Bind(nameof(RavenDatabaseSetting), ravenSettings);

        var response = await client.GetObjectAsync(ravenSettings.BucketName, ravenSettings.CertKey);
        await response.WriteResponseStreamToFileAsync(certLocalPath, true, CancellationToken.None);

        var certificate = new X509Certificate2(certLocalPath, ravenSettings.CertPass);
        return (ravenSettings, certificate);
    }

    private static X509Certificate2? LoadByThumbprint(string thumbprint)
    {
        using var certStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
        certStore.Open(OpenFlags.ReadOnly);

        var cert = certStore.Certificates.OfType<X509Certificate2?>()
            .FirstOrDefault(x => x?.Thumbprint == thumbprint);

        return cert;
    }
}