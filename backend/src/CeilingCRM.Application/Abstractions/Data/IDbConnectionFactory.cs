using System.Data.Common;

namespace CeilingCRM.Application.Abstractions.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}

