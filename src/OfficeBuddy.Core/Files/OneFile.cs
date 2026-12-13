namespace OfficeBuddy.Core.Files;

/// <summary>
/// Saves one file safely: it is written beside its target first, so a save that fails leaves an
/// existing file of that name, such as the original Document, unchanged.
/// </summary>
internal static class OneFile
{
    public static async Task WriteAsync(string path, byte[] content)
    {
        var fullPath = Path.GetFullPath(path);
        await SeveralFiles.WriteAsync(Path.GetDirectoryName(fullPath)!, [Path.GetFileName(fullPath)],
            (_, temporary) => File.WriteAllBytesAsync(temporary, content));
    }
}
