using Aprillz.MewUI;
using Aprillz.MewUI.Controls;

namespace FileMew;

internal sealed class FileMewApp
{
    private Window _window = null!;
    private FileMewViewModel _vm = null!;
    private ListBox _filesListBox = null!;

    public void Run()
    {
        _vm = new FileMewViewModel();

        var root = new Window()
            .Ref(out _window)
            .Title("FileMew")
            .Resizable(1000, 700)
            .Content(CreateMainContent());

        Application.Run(root);
    }

    private Element CreateMainContent()
    {
        return new DockPanel()
            .Padding(10)
            .LastChildFill()
            .Children(
                // 顶部：标题
                new Label()
                    .Text("FileMew")
                    .FontSize(20)
                    .Bold()
                    .DockTop()
                    .HorizontalAlignment(HorizontalAlignment.Center)
                    .Margin(0, 0, 0, 10),

                // 底部：操作栏与信息
                new StackPanel()
                    .DockBottom()
                    .Vertical()
                    .Spacing(5)
                    .Padding(0, 10, 0, 0)
                    .Children(
                        new StackPanel()
                            .Horizontal()
                            .Spacing(10)
                            .HorizontalAlignment(HorizontalAlignment.Center)
                            .Children(
                                new Button().Content("刷新预览").OnClick(_vm.UpdatePreview),
                                new Button().Content("执行重命名").OnClick(ExecuteRename)
                            ),
                        new Label()
                            .BindText(_vm.StatusText)
                            .HorizontalAlignment(HorizontalAlignment.Center),
                        new Label()
                            .Text(" -ZUOXIANGE- ")
                            .FontSize(10)
                            .HorizontalAlignment(HorizontalAlignment.Center)
                    ),

                // 中间：滚动区域
                new ScrollViewer()
                    .Content(
                        new StackPanel()
                            .Vertical()
                            .Spacing(15)
                            .Children(
                                CreateFileSection(),
                                CreateModeSelectionSection(),
                                CreateReplaceSection(),
                                CreateRenameSection(),
                                CreateAddStringSection()
                            )
                    )
            );
    }

    private Element CreateFileSection()
    {
        return new GroupBox()
            .Header("文件列表")
            .Content(
                new StackPanel()
                    .Vertical()
                    .Spacing(5)
                    .Children(
                        new StackPanel()
                            .Horizontal()
                            .Spacing(5)
                            .Children(
                                new Button()
                                    .Content("添加文件...")
                                    .OnClick(AddFiles),
                                new Button()
                                    .Content("移除选中")
                                    .OnClick(RemoveSelectedFile),
                                new Button()
                                    .Content("清空列表")
                                    .OnClick(ClearFiles)
                            ),
                        new ListBox()
                            .Ref(out _filesListBox)
                            .Height(150)
                            .ItemsSource(ItemsSource.Create(_vm.Files.Select(f => f.ToString()).ToList()))
                    )
            );
    }

    private Element CreateReplaceSection()
    {
        return new GroupBox()
            .Header("模式1: 查找与替换")
            .Content(
                new StackPanel()
                    .Vertical()
                    .Spacing(5)
                    .Children(
                        new Label().Text("查找内容:"),
                        new TextBox().BindText(_vm.OldText).OnTextChanged(_ => _vm.UpdatePreview()),

                        new Label().Text("替换为:"),
                        new TextBox().BindText(_vm.NewText).OnTextChanged(_ => _vm.UpdatePreview()),

                        new CheckBox()
                            .Text("使用正则表达式")
                            .BindIsChecked(_vm.UseRegex)
                    )
            );
    }

    private Element CreateRenameSection()
    {
        return new GroupBox()
            .Header("模式2: 批量重命名")
            .Content(
                new StackPanel()
                    .Vertical()
                    .Spacing(5)
                    .Children(
                        new Label().Text("新文件名前缀:"),
                        new TextBox().BindText(_vm.RenamePrefix).OnTextChanged(_ => _vm.UpdatePreview()),

                        new Label().Text("起始序号:"),
                        new TextBox().BindText(_vm.StartIndex).OnTextChanged(_ => _vm.UpdatePreview())
                    )
            );
    }

    private Element CreateAddStringSection()
    {
        return new GroupBox()
            .Header("模式3: 添加字符")
            .Content(
                new StackPanel()
                    .Vertical()
                    .Spacing(5)
                    .Children(
                        new Label().Text("要添加的字符:"),
                        new TextBox().BindText(_vm.AddText).OnTextChanged(_ => _vm.UpdatePreview()),

                        new CheckBox()
                            .Text("添加到尾部 (默认头部)")
                            .BindIsChecked(_vm.AddFromEnd)
                    )
            );
    }

    private Element CreateModeSelectionSection()
    {
        return new GroupBox()
            .Header("选择模式")
            .Content(
                new StackPanel()
                    .Horizontal()
                    .Spacing(10)
                    .Children(
                        new Button()
                            .Content("模式1: 查找替换")
                            .OnClick(() => _vm.SetMode(OperationMode.Replace)),
                        new Button()
                            .Content("模式2: 批量重命名")
                            .OnClick(() => _vm.SetMode(OperationMode.Rename)),
                        new Button()
                            .Content("模式3: 添加字符")
                            .OnClick(() => _vm.SetMode(OperationMode.AddString))
                    )
            );
    }

    // 逻辑方法

    private void AddFiles()
    {
        var options = new OpenFileDialogOptions
        {
            Owner = _window.Handle,
            Filter = "所有文件 (*.*)|*.*",
            Multiselect = true
        };

        var files = FileDialog.OpenFiles(options);
        if (files == null || files.Length <= 0) return;
        foreach (var file in files)
        {
            if (!_vm.Files.Any(f => f.OriginalPath == file))
            {
                _vm.Files.Add(new FileItem(file));
            }
        }
        _vm.UpdatePreview();
        RefreshFileList();
    }

    private void RemoveSelectedFile()
    {
        var selectedIndex = _filesListBox.SelectedIndex;
        if (selectedIndex >= 0 && selectedIndex < _vm.Files.Count)
        {
            _vm.Files.RemoveAt(selectedIndex);
            _vm.UpdatePreview();
            RefreshFileList();
        }
    }

    private void ClearFiles()
    {
        _vm.Files.Clear();
        _vm.UpdatePreview();
        RefreshFileList();
    }

    private void RefreshFileList()
    {
        // 刷新列表显示
        _filesListBox.ItemsSource(ItemsSource.Create(_vm.Files.Select(f => f.ToString()).ToList()));
        _filesListBox.InvalidateMeasure();
    }

    private void ExecuteRename()
    {
        if (_vm.Files.Count == 0)
        {
            MessageBox.Show(_window.Handle, "请先添加文件", "提示");
            return;
        }

        _vm.UpdatePreview();
        var updatedFiles = new List<FileItem>();
        int successCount = 0;
        int failCount = 0;

        foreach (var file in _vm.Files)
        {
            try
            {
                var newPath = Path.Combine(file.Directory, file.NewName);
                if (file.OriginalPath != newPath)
                {
                    // 检查目标文件是否存在
                    if (File.Exists(newPath))
                    {
                        // 简单处理：跳过
                        updatedFiles.Add(file);
                        failCount++;
                        continue;
                    }

                    File.Move(file.OriginalPath, newPath);
                    updatedFiles.Add(new FileItem(newPath));
                    successCount++;
                }
                else
                {
                    updatedFiles.Add(file);
                }
            }
            catch
            {
                updatedFiles.Add(file);
                failCount++;
            }
        }

        _vm.Files.Clear();
        _vm.Files.AddRange(updatedFiles);
        _vm.UpdatePreview();
        RefreshFileList();

        var msg = $"成功: {successCount}";
        if (failCount > 0) msg += $"\n失败/跳过: {failCount}";
        MessageBox.Show(_window.Handle, msg, "操作完成");
    }
}
