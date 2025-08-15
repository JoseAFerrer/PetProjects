namespace Infrastructure.RavenDb;

public class RavenDatabaseSetting
{
    public string[] Urls { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string CertPath { get; set; } = null!;
    public string CertPass { get; set; } = null!;
    public string BucketName { get; set; } = null!;
    public string CertKey { get; set; } = null!;
    public string Thumbprint { get; set; } = null!;
}