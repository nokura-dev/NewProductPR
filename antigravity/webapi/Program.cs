using System.Text;
using Evergreen.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

var csvLock = new SemaphoreSlim(1, 1);
var dataDir = Path.Combine(app.Environment.ContentRootPath, "Data");
var csvPath = Path.Combine(dataDir, "contacts.csv");

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/contact", async (ContactRequest request, ILogger<Program> logger) =>
{
    var validationError = ContactValidator.Validate(request);
    if (validationError is not null)
    {
        return Results.BadRequest(new { message = validationError });
    }

    var timestamp = DateTimeOffset.Now.ToString("yyyy-MM-dd HH:mm:ss");
    var row = string.Join(",",
        ContactValidator.EscapeCsv(timestamp),
        ContactValidator.EscapeCsv(request.Company),
        ContactValidator.EscapeCsv(request.Department ?? string.Empty),
        ContactValidator.EscapeCsv(request.Name),
        ContactValidator.EscapeCsv(request.Phone),
        ContactValidator.EscapeCsv(request.Email));

    await csvLock.WaitAsync();
    try
    {
        Directory.CreateDirectory(dataDir);
        var fileExists = File.Exists(csvPath);

        // Excelでの文字化けを防ぐためUTF-8 (BOM付き) で追記
        await using var stream = new FileStream(csvPath, FileMode.Append, FileAccess.Write, FileShare.Read);
        await using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        if (!fileExists)
        {
            await writer.WriteLineAsync("受信日時,会社名,所属,氏名,連絡先電話番号,連絡先メールアドレス");
        }

        await writer.WriteLineAsync(row);
    }
    finally
    {
        csvLock.Release();
    }

    logger.LogInformation("お問い合わせをCSVに追記しました: {Company} / {Name}", request.Company, request.Name);

    return Results.Ok(new { message = "お問い合わせを受け付けました。" });
});

app.Run();
