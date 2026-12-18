using Json.Schema;

namespace StangaNetLib.SchemaRegistry.Implementations;

/// <summary>
/// Parses JSON Schema text without touching <see cref="Json.Schema.SchemaRegistry.Global"/>.
/// </summary>
/// <remarks>
/// JsonSchema.Net 8+ registers every schema that declares <c>$id</c> in the global registry and
/// throws when the same <c>$id</c> is built twice. The registry parses the same content more than once
/// (validation on register, then per validator cache), so each parse gets its own local registry.
/// </remarks>
internal static class JsonSchemaParsing
{
    public static JsonSchema Parse(string jsonSchemaContent)
        => JsonSchema.FromText(jsonSchemaContent, new BuildOptions { SchemaRegistry = new Json.Schema.SchemaRegistry() });
}
