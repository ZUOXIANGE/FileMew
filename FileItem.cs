using System.IO;

namespace FileMew;

public class FileItem
{
    public string OriginalPath { get; }
    public string OriginalName { get; }
    public string Directory { get; }
    public string Extension { get; }

    public string NewName { get; set; } // 仅文件名，不含路径

    public FileItem(string path)
    {
        OriginalPath = path;
        Directory = Path.GetDirectoryName(path) ?? "";
        OriginalName = Path.GetFileNameWithoutExtension(path);
        Extension = Path.GetExtension(path);
        NewName = OriginalName + Extension; // 默认不变
    }

    public override string ToString()
    {
        var fullOriginal = OriginalName + Extension;
        if (fullOriginal == NewName)
            return fullOriginal;
        return $"{fullOriginal} -> {NewName}";
    }
}
