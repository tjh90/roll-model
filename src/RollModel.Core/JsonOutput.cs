using System.Text.Json;
using System.Text.Json.Serialization;

namespace RollModel.Core;

/// <summary>
/// Formats results for programs, as one line holding an array. The fields come from the
/// result types, so renaming a property there changes the output.
/// </summary>
public static class JsonOutput
{
    public static string Format(IReadOnlyList<RollResult> results) =>
        JsonSerializer.Serialize(results, JsonOutputContext.Default.IReadOnlyListRollResult) + "\n";
}

/// <summary>Generates the serializer at build time, because native executables cannot use reflection.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(IReadOnlyList<RollResult>))]
internal sealed partial class JsonOutputContext : JsonSerializerContext;
