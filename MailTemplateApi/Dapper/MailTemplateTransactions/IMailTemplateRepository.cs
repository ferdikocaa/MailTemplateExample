namespace MailTemplateApi.Dapper.MailTemplateTransactions;

public interface IMailTemplateRepository
{
    Task<int> AddAsync(MailTemplate template);
    Task<MailTemplate?> GetAsync(int id);
    Task<List<MailTemplate>> GetAllAsync();
    Task UpdateAsync(MailTemplate template);
}