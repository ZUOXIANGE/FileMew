using System.Text.RegularExpressions;
using Aprillz.MewUI;

namespace FileMew;

internal sealed class FileMewViewModel
{
    public List<FileItem> Files { get; } = new();

    public ObservableValue<OperationMode> CurrentMode { get; } = new(OperationMode.Replace);
    public ObservableValue<string> StatusText { get; } = new("就绪");

    public ObservableValue<string> OldText { get; } = new("");
    public ObservableValue<string> NewText { get; } = new("");
    public ObservableValue<bool> UseRegex { get; } = new();

    public ObservableValue<string> RenamePrefix { get; } = new("");
    public ObservableValue<string> StartIndex { get; } = new("0");

    public ObservableValue<string> AddText { get; } = new("");
    public ObservableValue<bool> AddFromEnd { get; } = new();

    public ObservableValue<bool> IsReplaceMode { get; } = new(true);
    public ObservableValue<bool> IsRenameMode { get; } = new(false);
    public ObservableValue<bool> IsAddMode { get; } = new(false);

    public void SetMode(OperationMode mode)
    {
        CurrentMode.Value = mode;
        IsReplaceMode.Value = mode == OperationMode.Replace;
        IsRenameMode.Value = mode == OperationMode.Rename;
        IsAddMode.Value = mode == OperationMode.AddString;

        UpdatePreview();
    }

    public void UpdatePreview()
    {
        var mode = CurrentMode.Value;

        // 针对重命名模式的特殊处理（需要索引）
        if (mode == OperationMode.Rename)
        {
            if (!int.TryParse(StartIndex.Value, out var index))
            {
                foreach (var file in Files) file.NewName = "索引错误";
                return;
            }
            var prefix = RenamePrefix.Value ?? "";
            foreach (var file in Files)
            {
                file.NewName = $"{prefix}{index}{file.Extension}";
                index++;
            }
        }
        else
        {
            foreach (var file in Files)
            {
                file.NewName = CalculateNewName(file);
            }
        }

        StatusText.Value = $"共 {Files.Count} 个文件 | 模式: {mode}";
    }

    private string CalculateNewName(FileItem file)
    {
        try
        {
            switch (CurrentMode.Value)
            {
                case OperationMode.Replace:
                    var oldText = OldText.Value;
                    var newText = NewText.Value ?? "";
                    if (string.IsNullOrEmpty(oldText)) return file.OriginalName + file.Extension;

                    if (UseRegex.Value)
                    {
                        try
                        {
                            return Regex.Replace(file.OriginalName, oldText, newText) + file.Extension;
                        }
                        catch
                        {
                            return "Regex Error";
                        }
                    }
                    else
                    {
                        return file.OriginalName.Replace(oldText, newText) + file.Extension;
                    }

                case OperationMode.Rename:
                    if (!int.TryParse(StartIndex.Value, out var startIdx)) return "Index Error";
                    // 这里需要知道文件在列表中的索引，为了简单，我们可能需要重新设计遍历逻辑
                    // 暂时先返回一个占位符，或者在 UpdatePreview 中使用 for 循环
                    return file.OriginalName + file.Extension; // 会在 UpdatePreview 的循环中覆盖

                case OperationMode.AddString:
                    var addText = AddText.Value ?? "";
                    if (string.IsNullOrEmpty(addText)) return file.OriginalName + file.Extension;

                    if (AddFromEnd.Value)
                        return file.OriginalName + addText + file.Extension;
                    else
                        return addText + file.OriginalName + file.Extension;

                default:
                    return file.OriginalName + file.Extension;
            }
        }
        catch
        {
            return "Error";
        }
    }
}
