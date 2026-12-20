namespace NoCodeRequests.Application.DTOs.Forms;

public record FormFieldSchemaDto(
    string Key,
    string Label,
    string Type,
    bool Required,
    List<string>? Options,
    int Order);
