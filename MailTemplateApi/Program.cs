using System.Text;
using MailTemplateApi;
using MailTemplateApi.Dapper.MailTemplateTransactions;
using MailTemplateApi.Sql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IMailTemplateRepository, MailTemplateRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/mailtemplates", async (MailTemplate template, IMailTemplateRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(template.FileName) || string.IsNullOrWhiteSpace(template.Content))
        return Results.BadRequest("FileName and Content are required.");

    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates");
    Directory.CreateDirectory(folderPath);

    var filePath = Path.Combine(folderPath, $"{template.FileName}.html");
    await File.WriteAllTextAsync(filePath, template.Content, Encoding.UTF8);


    var id = await repo.AddAsync(template);

    return Results.Ok(new
    {
        Message = "Template saved successfully",
        Id = id,
        FilePath = $"/templates/{template.FileName}.html"
    });
});

app.MapPut("/mailtemplates/{id:int}", async (int id, MailTemplate updatedTemplate, IMailTemplateRepository repo) =>
{
    // 🔹 Veritabanından mevcut template'i çek
    var existingTemplate = await repo.GetAsync(id);
    if (existingTemplate == null)
        return Results.NotFound($"Template with Id {id} not found.");

    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates");
    Directory.CreateDirectory(folderPath);

    // 🔹 Mevcut klasördeki tüm dosyaları kontrol et (id ile ilişkilendirilemeyenleri temizle)
    var oldFilePattern = Path.Combine(folderPath, $"{existingTemplate.FileName}.html");
    if (File.Exists(oldFilePattern))
    {
        try
        {
            File.Delete(oldFilePattern);
            Console.WriteLine($"[INFO] Deleted old template file: {oldFilePattern}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] Could not delete old file: {oldFilePattern} -> {ex.Message}");
        }
    }

    // 🔹 Yeni dosyayı oluştur
    var newFilePath = Path.Combine(folderPath, $"{updatedTemplate.FileName}.html");
    await File.WriteAllTextAsync(newFilePath, updatedTemplate.Content, Encoding.UTF8);

    // 🔹 DB kayıtlarını güncelle
    existingTemplate.Name = updatedTemplate.Name;
    existingTemplate.FileName = updatedTemplate.FileName;
    existingTemplate.Content = updatedTemplate.Content;

    await repo.UpdateAsync(existingTemplate);

    return Results.Ok(new
    {
        Message = "Template updated successfully",
        Id = existingTemplate.Id,
        FilePath = $"/templates/{existingTemplate.FileName}.html"
    });
});

app.MapPost("/sendmail/{id}", async (int templateId, IMailTemplateRepository repo) =>
{
    // DB’den template çek
    var template = await repo.GetAsync(templateId);
    if (template == null)
        return Results.NotFound("Template not found.");

    // Dosyadan oku
    var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates", template.Name + ".html");
    if (!File.Exists(templatePath))
        return Results.NotFound("Template file not found.");

    string mailContent = await File.ReadAllTextAsync(templatePath, Encoding.UTF8);

    // Dinamik değerler
    var replacements = new Dictionary<string, string>
    {
        { "{{Name}}", "Ferdi Koca" },
        { "{{ActivationLink}}", "https://www.ferdikoca.com.tr" },
        { "{{Company}}", "Software Development" },
        { "{{Year}}", DateTime.UtcNow.Year.ToString() }
    };

    foreach (var pair in replacements)
        mailContent = mailContent.Replace(pair.Key, pair.Value);

    // Fake send
    var outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "fake-mails");
    Directory.CreateDirectory(outputFolder);

    var outputFileName = $"{template.FileName}-sent-{DateTime.UtcNow.Ticks}.html";
    var outputPath = Path.Combine(outputFolder, outputFileName);

    await File.WriteAllTextAsync(outputPath, mailContent, Encoding.UTF8);
    Console.WriteLine($"[FAKE SEND] Mail content saved to {outputPath}");

    return Results.Ok(new
    {
        Message = "Mail sent (fake). Check output file.",
        FilePath = $"/fake-mails/{outputFileName}"
    });
});


app.Run();