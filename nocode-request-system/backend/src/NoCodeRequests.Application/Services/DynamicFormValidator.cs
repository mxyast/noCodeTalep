using System.Globalization;
using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;
using NoCodeRequests.Application.Interfaces;

namespace NoCodeRequests.Application.Services;

public class DynamicFormValidator : IDynamicFormValidator
{
    public List<string> Validate(List<FormFieldSchemaDto> fields, JsonElement data, bool enforceRequired)
    {
        var errors = new List<string>();

        if (data.ValueKind != JsonValueKind.Object)
        {
            errors.Add("Form verisi geçerli bir JSON nesnesi olmalıdır.");
            return errors;
        }

        foreach (var field in fields)
        {
            var hasProperty = data.TryGetProperty(field.Key, out var value);
            var isEmpty = !hasProperty
                || value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
                || (value.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(value.GetString()));

            if (enforceRequired && field.Required && isEmpty)
            {
                errors.Add($"'{field.Label}' alanı zorunludur.");
                continue;
            }

            if (isEmpty) continue;

            switch (field.Type.ToLowerInvariant())
            {
                case "text":
                    if (value.ValueKind != JsonValueKind.String)
                        errors.Add($"'{field.Label}' metin olmalıdır.");
                    break;

                case "number":
                    var isValidNumber = value.ValueKind == JsonValueKind.Number
                        || (value.ValueKind == JsonValueKind.String
                            && decimal.TryParse(value.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out _));

                    if (!isValidNumber)
                        errors.Add($"'{field.Label}' geçerli bir sayı olmalıdır.");
                    break;

                case "date":
                    if (value.ValueKind != JsonValueKind.String || !DateOnly.TryParse(value.GetString(), out _))
                        errors.Add($"'{field.Label}' geçerli bir tarih (YYYY-MM-DD) olmalıdır.");
                    break;

                case "select":
                    var selected = value.ValueKind == JsonValueKind.String ? value.GetString() : null;
                    if (selected is null || field.Options is null || !field.Options.Contains(selected))
                        errors.Add($"'{field.Label}' için geçersiz bir seçenek gönderildi.");
                    break;
            }
        }

        return errors;
    }
}