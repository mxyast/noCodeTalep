using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;
using NoCodeRequests.Application.Services;

namespace NoCodeRequests.Tests;

public class DynamicFormValidatorTests
{
    private readonly DynamicFormValidator _validator = new();

    private static List<FormFieldSchemaDto> SampleFields =>
    [
        new("employeeName", "Çalışan", "text", true, null, 1),
        new("equipmentType", "Ekipman Türü", "select", true, ["Laptop", "Monitör", "Kulaklık"], 2),
        new("neededDate", "İhtiyaç Tarihi", "date", true, null, 3),
        new("amount", "Tutar", "number", true, null, 4),
        new("description", "Açıklama", "text", false, null, 5)
    ];

    [Fact]
    public void Validate_ValidData_ReturnsNoErrors()
    {
        using var doc = JsonDocument.Parse("""
            {
              "employeeName": "Ayşe Yılmaz",
              "equipmentType": "Laptop",
              "neededDate": "2026-12-30",
              "amount": 45000,
              "description": "Geliştirme için"
            }
            """);

        var errors = _validator.Validate(SampleFields, doc.RootElement, enforceRequired: true);
        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_MissingRequiredFieldsOnSubmit_ReturnsErrors()
    {
        using var doc = JsonDocument.Parse("""{ "description": "Sadece açıklama" }""");

        var errors = _validator.Validate(SampleFields, doc.RootElement, enforceRequired: true);
        Assert.Equal(4, errors.Count);
    }

    [Fact]
    public void Validate_MissingRequiredFieldsOnDraft_ReturnsNoErrors()
    {
        using var doc = JsonDocument.Parse("""{ "employeeName": "Ayşe Yılmaz" }""");

        var errors = _validator.Validate(SampleFields, doc.RootElement, enforceRequired: false);
        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_InvalidTypesAndSelectOption_ReturnsAllTypeErrors()
    {
        using var doc = JsonDocument.Parse("""
            {
              "employeeName": "Ayşe",
              "equipmentType": "OlmayanSecenek",
              "neededDate": "99-99-2026",
              "amount": "sayi-degil"
            }
            """);

        var errors = _validator.Validate(SampleFields, doc.RootElement, enforceRequired: true);
        Assert.Equal(3, errors.Count);
    }

    [Fact]
    public void Validate_NonObjectPayload_ReturnsError()
    {
        using var doc = JsonDocument.Parse("""["liste", "gecersiz"]""");

        var errors = _validator.Validate(SampleFields, doc.RootElement, enforceRequired: true);
        Assert.Single(errors);
    }
}