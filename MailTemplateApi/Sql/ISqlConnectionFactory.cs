using System.Data;

namespace MailTemplateApi.Sql;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}