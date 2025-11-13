using Dapper;
using MailTemplateApi.Models;
using System.Data;
using MailTemplateApi.Dapper.MailTemplateTransactions;

namespace MailTemplateApi.Sql;

public class MailTemplateRepository : IMailTemplateRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly IWebHostEnvironment _env;

    public MailTemplateRepository(ISqlConnectionFactory connectionFactory, IWebHostEnvironment env)
    {
        _connectionFactory = connectionFactory;
        _env = env;
    }

    private string TemplateFolderPath => Path.Combine(_env.ContentRootPath, "MailTemplates");

    public async Task<int> AddAsync(MailTemplate template)
    {
        if (!Directory.Exists(TemplateFolderPath))
            Directory.CreateDirectory(TemplateFolderPath);

        // Dosya adı belirle
        var fileName = $"{template.Name}_{Guid.NewGuid():N}.html";
        var filePath = Path.Combine(TemplateFolderPath, fileName);

        // HTML dosyasını fiziksel olarak kaydet
        await File.WriteAllTextAsync(filePath, template.Content ?? "");

        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            INSERT INTO MailTemplates (Name, FileName, CreatedAt, UpdatedAt)
            VALUES (@Name, @FileName, GETDATE(), GETDATE());
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        var id = await connection.ExecuteScalarAsync<int>(sql, new { template.Name, FileName = fileName });
        return id;
    }

    public async Task<MailTemplate?> GetAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM MailTemplates WHERE Id = @Id";
        var template = await connection.QueryFirstOrDefaultAsync<MailTemplate>(sql, new { Id = id });
        if (template == null) return null;

        var filePath = Path.Combine(TemplateFolderPath, template.FileName);
        if (File.Exists(filePath))
            template.Content = await File.ReadAllTextAsync(filePath);

        return template;
    }

    public async Task<List<MailTemplate>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        const string sql = "SELECT * FROM MailTemplates ORDER BY CreatedAt DESC";
        var list = (await connection.QueryAsync<MailTemplate>(sql)).ToList();

        return list;
    }

    public async Task UpdateAsync(MailTemplate template)
    {
        var filePath = Path.Combine(TemplateFolderPath, template.FileName);
        if (File.Exists(filePath))
            await File.WriteAllTextAsync(filePath, template.Content ?? "");

        using var connection = _connectionFactory.CreateConnection();
        const string sql = @"
            UPDATE MailTemplates 
            SET Name = @Name, UpdatedAt = GETDATE()
            WHERE Id = @Id";
        await connection.ExecuteAsync(sql, template);
    }
}

