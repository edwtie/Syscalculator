#nullable enable
using System.Text.Json;

namespace Tiedragon.ToolEditor;

internal sealed class ToolEditorPackageProfile
{
    private const string ProfileFileName = "tool-editor.package.json";

    public string Producer { get; init; } = "Tiedragon";
    public string ProductName { get; init; } = "Syscalculator";
    public string SoftwareId { get; init; } = "tiedragon.syscalculator";
    public string PackageIdPrefix { get; init; } = "tiedragon.language.";
    public string ObjectPackageFilePrefix { get; init; } = "Syscalculator.Language.";
    public string CompiledPackageFilePrefix { get; init; } = "Syscalculator-";
    public string FallbackLanguage { get; init; } = "eng";

    public static ToolEditorPackageProfile LoadDefault()
    {
        var path = FindProfilePath();
        if (path is null)
            return new ToolEditorPackageProfile();

        try
        {
            return JsonSerializer.Deserialize<ToolEditorPackageProfile>(
                    File.ReadAllText(path),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ??
                new ToolEditorPackageProfile();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ToolEditorDebugger.Log("Package profile could not be loaded: " + ex.Message);
            return new ToolEditorPackageProfile();
        }
    }

    private static string? FindProfilePath()
    {
        var localPath = Path.Combine(AppContext.BaseDirectory, ProfileFileName);
        if (File.Exists(localPath))
            return localPath;

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "Tiedragon.ToolEditor", ProfileFileName);
            if (File.Exists(candidate))
                return candidate;

            directory = directory.Parent;
        }

        return null;
    }
}
