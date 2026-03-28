using System.ComponentModel.DataAnnotations;

namespace PlaylistGenerator.Console;

/// <summary>
/// Strongly-typed representation of the "MusicSettings" section in appsettings.json.
/// Validated at startup via <see cref="OptionsBuilderDataAnnotationsExtensions"/>.
/// </summary>
public sealed class MusicSettings
{
    public const string Section = "MusicSettings";

    [Required(AllowEmptyStrings = false)]
    public string RootMusicFolder { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string OutputFolder { get; init; } = string.Empty;

    /// <summary>
    /// Audio file extensions to include. Must start with a dot, e.g. ".mp3".
    /// Defaults to the five most common lossless/lossy formats.
    /// </summary>
    [MinLength(1)]
    public string[] Extensions { get; init; } =
        [ ".mp3", ".flac", ".wav", ".ogg", ".m4a" ];

    /// <summary>
    /// SQLite database file path. Relative paths are resolved from the working directory.
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string DatabasePath { get; init; } = "playlist-generator.db";
}
