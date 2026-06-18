using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FQ26L008_DemoSecurity.Domains.Entities
{
    internal class DbConfig(string dataSource, int port, string database, string userId, string passwd)
    {
        internal string DataSource { get; } = dataSource;
        internal int Port { get; } = port;
        internal string Database { get; } = database;
        internal string UserId { get; } = userId;
        internal string Passwd { get; } = passwd;

        internal string ConnectionString => $"Data Source={DataSource};Initial Catalog={Database};User ID={UserId};Password={Passwd};Encrypt=True;Trust Server Certificate=True";
    }
}
