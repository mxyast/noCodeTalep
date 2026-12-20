using System.Text.Json;
using NoCodeRequests.Application.DTOs.Forms;

namespace NoCodeRequests.Application.Interfaces;

public interface IDynamicFormValidator
{
    List<string> Validate(List<FormFieldSchemaDto> fields, JsonElement data, bool enforceRequired);
}