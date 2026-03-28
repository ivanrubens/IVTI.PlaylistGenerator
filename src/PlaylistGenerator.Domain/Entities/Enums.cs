namespace PlaylistGenerator.Domain.Entities;

/// <summary>Lifecycle state of a scanned folder.</summary>
public enum ScanStatus
{
    /// <summary>Not yet processed in the current scan run.</summary>
    Pending,

    /// <summary>Scan completed successfully.</summary>
    Scanned,

    /// <summary>Folder existed before but was not found on the last scan (likely deleted/moved).</summary>
    Missing,

    /// <summary>An error occurred while scanning this folder.</summary>
    Error
}

/// <summary>Lifecycle state of a music file discovered during scanning.</summary>
public enum FileStatus
{
    /// <summary>File exists on disk and is up to date.</summary>
    Active,

    /// <summary>File is new — added since the last scan.</summary>
    Added,

    /// <summary>File was modified (size or timestamp changed) since the last scan.</summary>
    Modified,

    /// <summary>File was present in the DB but not found on the last scan (deleted or renamed).</summary>
    Removed
}
