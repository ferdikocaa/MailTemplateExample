namespace MailTemplateApi;

public class MailTemplate
{
    public int Id { get; set; }
    public string Name { get; set; } // Şablon ismi
    public string FileName { get; set; } // Fiziksel dosya ismi
    public string Content { get; set; } // Opsiyonel, DB için
}