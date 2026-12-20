using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;
using NoCodeRequests.Application.Interfaces;
using NoCodeRequests.Domain.Entities;

namespace NoCodeRequests.Application.Services;

public class FormDefinitionService(IFormDefinitionRepository repository) : IFormDefinitionService
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "text", "number", "date", "select"
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<FormSummaryResponse>> GetAllAsync(bool isAdmin, CancellationToken ct = default)
    {
        var forms = await repository.GetAllAsync(includeInactive: isAdmin, ct);

        return forms.Select(f =>
        {
            var fields = DeserializeFields(f.SchemaJson);
            return new FormSummaryResponse(
                f.Id, f.Name, f.Description, f.IsActive, fields.Count, f.CreatedAt, f.UpdatedAt);
        }).ToList();
    }

    public async Task<FormDetailResponse> GetByIdAsync(Guid id, bool isAdmin, CancellationToken ct = default)
    {
        var form = await repository.GetByIdAsync(id, ct);

        if (form is null || (!isAdmin && !form.IsActive))
            throw new KeyNotFoundException("Form tanımı bulunamadı.");

        return ToDetailResponse(form);
    }

    public async Task<FormDetailResponse> CreateAsync(
        CreateFormRequest request,
        Guid adminUserId,
        CancellationToken ct = default)
    {
        var normalizedFields = ValidateAndNormalizeFields(request.Fields);
        var now = DateTime.UtcNow;

        var form = new FormDefinition
        {
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsActive = request.IsActive,
            SchemaJson = JsonSerializer.Serialize(new FormSchemaDto(normalizedFields), JsonOptions),
            CreatedByUserId = adminUserId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await repository.AddAsync(form, ct);
        await repository.SaveChangesAsync(ct);

        return ToDetailResponse(form);
    }

    public async Task<FormDetailResponse> UpdateAsync(
        Guid id,
        UpdateFormRequest request,
        CancellationToken ct = default)
    {
        var form = await repository.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Form tanımı bulunamadı.");

        var normalizedFields = ValidateAndNormalizeFields(request.Fields);

        form.Name = request.Name.Trim();
        form.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        form.IsActive = request.IsActive;
        form.SchemaJson = JsonSerializer.Serialize(new FormSchemaDto(normalizedFields), JsonOptions);
        form.UpdatedAt = DateTime.UtcNow;

        await repository.SaveChangesAsync(ct);

        return ToDetailResponse(form);
    }

    private static List<FormFieldSchemaDto> ValidateAndNormalizeFields(List<FormFieldSchemaDto> fields)
    {
        if (fields is null || fields.Count == 0)
            throw new ArgumentException("Form en az bir alan içermelidir.");

        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<FormFieldSchemaDto>();

        for (var i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            var key = f.Key?.Trim() ?? string.Empty;
            var label = f.Label?.Trim() ?? string.Empty;
            var type = f.Type?.Trim().ToLowerInvariant() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Her alanın bir anahtar (key) değeri olmalıdır.");

            if (!keys.Add(key))
                throw new ArgumentException($"'{key}' alan anahtarı birden fazla kez kullanılamaz.");

            if (string.IsNullOrWhiteSpace(label))
                throw new ArgumentException($"'{key}' alanı için etiket (label) zorunludur.");

            if (!AllowedTypes.Contains(type))
                throw new ArgumentException($"'{key}' alanı için geçersiz tip: '{type}'. İzin verilenler: text, number, date, select.");

            List<string>? cleanOptions = null;
            if (type == "select")
            {
                cleanOptions = f.Options?
                    .Select(o => o.Trim())
                    .Where(o => !string.IsNullOrWhiteSpace(o))
                    .Distinct()
                    .ToList();

                if (cleanOptions is null || cleanOptions.Count == 0)
                    throw new ArgumentException($"'{label}' seçim alanı için en az bir seçenek girilmelidir.");
            }

            result.Add(new FormFieldSchemaDto(key, label, type, f.Required, cleanOptions, f.Order > 0 ? f.Order : i + 1));
        }

        return result.OrderBy(x => x.Order).ToList();
    }

    private static List<FormFieldSchemaDto> DeserializeFields(string schemaJson)
    {
        var schema = JsonSerializer.Deserialize<FormSchemaDto>(schemaJson, JsonOptions);
        return schema?.Fields.OrderBy(f => f.Order).ToList() ?? [];
    }

    private static FormDetailResponse ToDetailResponse(FormDefinition form) =>
        new(form.Id, form.Name, form.Description, form.IsActive, DeserializeFields(form.SchemaJson), form.CreatedAt, form.UpdatedAt);
}