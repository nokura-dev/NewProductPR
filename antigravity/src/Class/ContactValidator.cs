using System.Text.RegularExpressions;

namespace Evergreen.Common;

public record ContactRequest(
    string Company,
    string? Department,
    string Name,
    string Phone,
    string Email
);

public static class ContactValidator
{
    public static string? Validate(ContactRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Company) || req.Company.Length > 100)
            return "会社名は1〜100文字で入力してください。";

        if (req.Department is not null && req.Department.Length > 100)
            return "所属は100文字以内で入力してください。";

        if (string.IsNullOrWhiteSpace(req.Name) || req.Name.Length > 50)
            return "氏名は1〜50文字で入力してください。";

        if (string.IsNullOrWhiteSpace(req.Phone) || !Regex.IsMatch(req.Phone, @"^[0-9\-]{10,15}$"))
            return "連絡先電話番号は10〜15文字の半角数字・ハイフンで入力してください。";

        if (string.IsNullOrWhiteSpace(req.Email) || req.Email.Length > 254 || !req.Email.Contains('@'))
            return "連絡先メールアドレスを正しい形式で入力してください。";

        return null;
    }

    public static string EscapeCsv(string value)
    {
        var sanitized = value.Replace("\r\n", " ").Replace("\n", " ").Replace("\r", " ");
        if (sanitized.Contains(',') || sanitized.Contains('"'))
        {
            return $"\"{sanitized.Replace("\"", "\"\"")}\"";
        }
        return sanitized;
    }
}
