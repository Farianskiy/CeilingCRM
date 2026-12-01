using System.Data.Common;
using CeilingCRM.Application.Abstractions.Data;
using Npgsql;

namespace CeilingCRM.Infrastructure.Postgres;

public sealed class NpgsqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public DbConnection CreateConnection() => new NpgsqlConnection(connectionString);
}

