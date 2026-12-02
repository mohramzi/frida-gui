using FridaGui.Extensions.Commands;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FridaGui.Components
{
    public class FileExplorerControl : UserControl
    {
        private Panel leftPanel;
        private Splitter splitter;
        private Panel rightPanel;

        private TreeView tree;
        private ListView list;
        private ToolStrip breadcrumb;
        private ImageList smallIcons;

        private readonly string tempPullRoot = Path.Combine(Path.GetTempPath(), "FridaGuiAdbDrag");
        private readonly HashSet<string> populatedPaths = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);

        private int sortColumn = 0;
        private bool sortAsc = true;

        #region P/Invoke Definitions

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        private const uint SHGFI_ICON = 0x100;
        private const uint SHGFI_OPENICON = 0x2;
        private const uint SHGFI_SMALLICON = 0x1;
        private const uint SHGFI_USEFILEATTRIBUTES = 0x10;
        private const uint FILE_ATTRIBUTE_DIRECTORY = 0x10;
        private const uint FILE_ATTRIBUTE_NORMAL = 0x80;

        #endregion

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DeviceSerial { get; set; } = null;

        public FileExplorerControl()
        {
            InitializeComponent();
            BuildUI();
            Directory.CreateDirectory(tempPullRoot);
            _ = LoadRootAsync();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            Name = "FileExplorerControl";
            Size = new Size(1200, 700);
            ResumeLayout(false);
        }

        private void BuildUI()
        {
            breadcrumb = new ToolStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden };
            Controls.Add(breadcrumb);

            leftPanel = new Panel { Dock = DockStyle.Left, Width = 300, MinimumSize = new Size(120, 0) };
            // beri sedikit padding supaya treeview "agak ke kanan"
            leftPanel.Padding = new Padding(8, 0, 0, 0);
            splitter = new Splitter { Dock = DockStyle.Left, MinExtra = 50, MinSize = 60 };
            rightPanel = new Panel { Dock = DockStyle.Fill };

            Controls.Add(rightPanel);
            Controls.Add(splitter);
            Controls.Add(leftPanel);

            breadcrumb.BringToFront();
            rightPanel.BringToFront();

            smallIcons = new ImageList { ColorDepth = ColorDepth.Depth32Bit, ImageSize = new Size(16, 16) };
            try
            {
                var (folderClosedBmp, _) = GetSystemIcon("folder", true, false);

                if (folderClosedBmp != null)
                    smallIcons.Images.Add("folder_closed", folderClosedBmp);

                var (folderOpenBmp, _) = GetSystemIcon("folder", true, true);

                if (folderOpenBmp != null)
                    smallIcons.Images.Add("folder_open", folderOpenBmp);
            }
            catch { }

            if (!smallIcons.Images.ContainsKey("folder_closed"))
                smallIcons.Images.Add("folder_closed", SystemIcons.WinLogo.ToBitmap());

            if (!smallIcons.Images.ContainsKey("folder_open"))
                smallIcons.Images.Add("folder_open", SystemIcons.WinLogo.ToBitmap());

            try
            {
                var (fileBmp, _) = GetSystemIcon("file.txt", false);
                if (fileBmp != null)
                    smallIcons.Images.Add("file", fileBmp);
            }
            catch { }

            if (!smallIcons.Images.ContainsKey("file"))
                smallIcons.Images.Add("file", SystemIcons.WinLogo.ToBitmap());

            tree = new BufferedTreeView
            {
                Dock = DockStyle.Fill,
                HideSelection = false,
                HotTracking = true,
                ImageList = smallIcons,
                ShowPlusMinus = true,
                AllowDrop = false,
                ItemHeight = 24,
                ShowLines = false,
                FullRowSelect = true
            };

            tree.BeforeExpand += Tree_BeforeExpand;
            tree.AfterSelect += Tree_AfterSelect;
            tree.NodeMouseClick += Tree_NodeMouseClick;
            leftPanel.Controls.Add(tree);

            SetWindowTheme(tree.Handle, "Explorer", null);

            list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                MultiSelect = true,
                SmallImageList = smallIcons,
                HeaderStyle = ColumnHeaderStyle.Clickable,
                Scrollable = true,
                HideSelection = false,
                AllowDrop = true
            };

            list.Columns.Add("Name", 200);
            list.Columns.Add("Type", 80);
            list.Columns.Add("Size", 70, HorizontalAlignment.Right);
            list.Columns.Add("Modified", 120);
            list.Columns.Add("Permissions", 80);

            list.ColumnClick += List_ColumnClick;
            list.DoubleClick += List_DoubleClick;
            list.ItemDrag += List_ItemDrag;
            list.DragEnter += List_DragEnter;
            list.DragOver += List_DragOver;
            list.DragDrop += List_DragDrop;
            list.ContextMenuStrip = BuildContextMenu();
            rightPanel.Controls.Add(list);

            UpdateBreadcrumb("/");
        }

        private ContextMenuStrip BuildContextMenu()
        {
            var c = new ContextMenuStrip();
            c.Items.Add("Open").Click += async (s, e) => await ContextOpenAsync();
            c.Items.Add("Pull to PC").Click += async (s, e) => await ContextPullAsync();
            c.Items.Add("Push from PC").Click += async (s, e) => await ContextPushAsync();
            c.Items.Add(new ToolStripSeparator());
            c.Items.Add("Rename").Click += async (s, e) => await ContextRenameAsync();
            c.Items.Add("Delete").Click += async (s, e) => await ContextDeleteAsync();
            c.Items.Add(new ToolStripSeparator());
            c.Items.Add("Chmod").Click += async (s, e) => await ContextChmodAsync();
            c.Items.Add("Properties (raw)").Click += (s, e) => ContextProperties();
            return c;
        }

        #region Tree

        private async Task LoadRootAsync()
        {
            tree.Nodes.Clear();
            populatedPaths.Clear();
            var root = new TreeNode("/") { Tag = "/", ImageKey = "folder_closed", SelectedImageKey = "folder_open" };
            root.Nodes.Add(new TreeNode("Loading..."));
            tree.Nodes.Add(root);
            await NavigateToAsync("/");
            tree.SelectedNode = root;
            root.Expand();
        }

        private async void Tree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            var node = e.Node;
            if (node?.Tag is string path && !string.IsNullOrEmpty(path))
            {
                lock (populatedPaths)
                {
                    if (populatedPaths.Contains(path)) return;
                    populatedPaths.Add(path);
                }
                node.TreeView.BeginUpdate();
                try
                {
                    if (node.Nodes.Count > 0 && node.Nodes[0].Tag == null) node.Nodes.Clear();
                    await PopulateDirectoriesAsync(node);
                }
                catch
                {
                    lock (populatedPaths)
                    {
                        if (populatedPaths.Contains(path)) populatedPaths.Remove(path);
                    }
                    node.Nodes.Clear();
                    node.Nodes.Add(new TreeNode("(error)") { ForeColor = Color.Gray });
                }
                finally
                {
                    node.TreeView.EndUpdate();
                }
            }
        }

        private async void Tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is string path && !string.IsNullOrEmpty(path))
                await NavigateToAsync(path);
        }

        private void Tree_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            tree.SelectedNode = e.Node;
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    // Hanya toggle jika user mengklik pada plus/minus (expand glyph) atau ikon,
                    // bukan saat mengklik label/kanan node.
                    var info = tree.HitTest(e.Location);
                    if (info.Location == TreeViewHitTestLocations.PlusMinus || info.Location == TreeViewHitTestLocations.Image || info.Location == TreeViewHitTestLocations.StateImage)
                    {
                        e.Node.Toggle();
                    }
                }
                catch { /* jangan biarkan UI crash kalau HitTest gagal */ }
            }
        }

        private async Task PopulateDirectoriesAsync(TreeNode parent)
        {
            if (!(parent?.Tag is string path) || string.IsNullOrEmpty(path))
                return;

            List<FileEntry> dirs;
            try
            {
                dirs = await AdbFileManager.ListDirectories(path, DeviceSerialOption()) ?? new List<FileEntry>();
            }
            catch (Exception ex)
            {
                parent.Nodes.Add(new TreeNode($"(error: {ex.Message})") { ForeColor = Color.Gray });
                throw;
            }

            if (parent.TreeView?.InvokeRequired ?? false)
                parent.TreeView.Invoke(new Action(() => AddChildrenToNode(parent, dirs)));
            else
                AddChildrenToNode(parent, dirs);
        }

        private void AddChildrenToNode(TreeNode parent, IEnumerable<FileEntry> dirs)
        {
            if (parent == null || dirs == null)
                return;

            foreach (var d in dirs.OrderBy(x => x.Name, StringComparer.InvariantCultureIgnoreCase))
            {
                try
                {
                    // Cegah duplikasi node dengan path sama
                    bool exists = parent.Nodes
                        .Cast<TreeNode>()
                        .Any(n => n.Tag is string p && PathsEqual(p, d.FullPath));

                    if (exists)
                        continue;

                    var child = new TreeNode(d.Name)
                    {
                        Tag = d.FullPath,
                        ImageKey = "folder_closed",
                        SelectedImageKey = "folder_open"
                    };
                    if (!(d.Permissions ?? string.Empty).Contains('?'))
                        child.Nodes.Add(new TreeNode());

                    parent.Nodes.Add(child);
                }
                catch
                {
                }
            }
        }

        #endregion

        #region Navigation & List population

        private async Task NavigateToAsync(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            UpdateBreadcrumb(path);
            list.BeginUpdate();
            list.Items.Clear();
            List<FileEntry> dirs = null, files = null;

            try
            {
                dirs = await AdbFileManager.ListDirectories(path, DeviceSerialOption());
                files = await AdbFileManager.ListFiles(path, DeviceSerialOption());
            }
            catch (Exception ex)
            {
                list.Items.Add(new ListViewItem($"Error: {ex.Message}") { ForeColor = Color.Red });
                list.EndUpdate();
                return;
            }

            bool permissionDenied =
                (dirs?.Any(d => d.RawListing?.Contains("Permission denied") ?? false) ?? false) ||
                (files?.Any(f => f.RawListing?.Contains("Permission denied") ?? false) ?? false);

            if (permissionDenied)
            {
                list.Items.Add(new ListViewItem("Permission denied")
                {
                    ForeColor = Color.Gray
                });

                list.EndUpdate();

                return;
            }

            if (dirs != null)
            {
                foreach (var d in dirs.OrderBy(x => x.Name, StringComparer.InvariantCultureIgnoreCase))
                {
                    var item = new ListViewItem(d.Name)
                    {
                        Tag = d,
                        ImageKey = "folder_closed"
                    };
                    item.SubItems.AddRange(new[]
                    {
                        "Folder",
                        "",
                        d.ModifiedTime?.ToString() ?? "",
                        d.Permissions ?? ""
                    });
                    list.Items.Add(item);
                }
            }

            if (files != null)
            {
                foreach (var f in files.OrderBy(x => x.Name, StringComparer.InvariantCultureIgnoreCase))
                {
                    var item = new ListViewItem(f.Name)
                    {
                        Tag = f,
                        ImageKey = GetIconKeyForPath(f.FullPath, false)
                    };
                    item.SubItems.AddRange(new[]
                    {
                        Path.GetExtension(f.Name) ?? "",
                        f.Size.HasValue ? FormatSize(f.Size.Value) : "",
                        f.ModifiedTime?.ToString() ?? "",
                        f.Permissions ?? ""
                    });
                    list.Items.Add(item);
                }
            }

            list.EndUpdate();
            SelectTreeNodeByPath(path);
        }

        private void UpdateBreadcrumb(string path)
        {
            breadcrumb.Items.Clear();
            if (string.IsNullOrEmpty(path))
                return;

            var rootBtn = new ToolStripButton("/") { Tag = "/" };
            rootBtn.Click += async (s, e) =>
            {
                await NavigateToAsync("/");
                SelectTreeNodeByPath("/");
            };
            breadcrumb.Items.Add(rootBtn);
            var parts = path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var accum = "/";

            foreach (var p in parts)
            {
                accum = accum == "/" ? "/" + p : accum.TrimEnd('/') + "/" + p;
                var b = new ToolStripButton(p) { Tag = accum };
                b.Click += async (s, e) =>
                {
                    var target = ((ToolStripButton)s).Tag as string;
                    await NavigateToAsync(target);
                    SelectTreeNodeByPath(target);
                };
                breadcrumb.Items.Add(b);
            }
        }

        private void SelectTreeNodeByPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            // Coba cari node yang sudah ada dulu
            var node = FindNodeByPath(tree.Nodes, path);

            // Kalau belum ketemu, paksa buat node sepanjang path
            if (node == null)
                node = EnsureNodeByPath(path);

            if (node != null)
            {
                tree.SelectedNode = node;
                node.EnsureVisible();
            }
        }

        private TreeNode FindNodeByPath(TreeNodeCollection nodes, string path)
        {
            if (nodes == null) return null;
            foreach (TreeNode n in nodes)
            {
                if (n.Tag is string p && PathsEqual(p, path))
                    return n;

                var c = FindNodeByPath(n.Nodes, path);
                if (c != null) return c;
            }

            return null;
        }

        private TreeNode EnsureNodeByPath(string path)
        {
            if (string.IsNullOrEmpty(path) || tree.Nodes.Count == 0)
                return null;

            path = NormalizeAndroidPath(path);

            // Pastikan root adalah "/"
            var root = tree.Nodes[0];
            if (!(root.Tag is string rootPath) || !PathsEqual(rootPath, "/"))
                return null;

            if (PathsEqual(path, "/"))
                return root;

            var parts = path.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var accum = "/";
            TreeNode current = root;

            foreach (var part in parts)
            {
                accum = accum == "/" ? "/" + part : accum + "/" + part;

                // Cari anak dengan Tag = accum
                var next = current.Nodes
                    .Cast<TreeNode>()
                    .FirstOrDefault(n => n.Tag is string p && PathsEqual(p, accum));

                // Kalau belum ada, buat node baru
                if (next == null)
                {
                    next = new TreeNode(part)
                    {
                        Tag = accum,
                        ImageKey = "folder_closed",
                        SelectedImageKey = "folder_open"
                    };

                    current.Nodes.Add(next);
                }

                current = next;
            }

            return current;
        }

        private static bool PathsEqual(string a, string b) =>
            string.Equals(NormalizeAndroidPath(a), NormalizeAndroidPath(b), StringComparison.InvariantCultureIgnoreCase);

        private static string NormalizeAndroidPath(string p)
        {
            if (string.IsNullOrEmpty(p)) return p;
            var s = Regex.Replace(p, "/{2,}", "/");
            return (s.Length > 1 && s.EndsWith("/")) ? s.TrimEnd('/') : s;
        }

        #endregion

        #region List events & handlers

        private void List_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == sortColumn)
                sortAsc = !sortAsc;
            else
            {
                sortColumn = e.Column;
                sortAsc = true;
            }

            list.ListViewItemSorter = new ListViewItemComparer(sortColumn, sortAsc);
        }

        private async void List_DoubleClick(object sender, EventArgs e)
        {
            await HandleOpenActionAsync();
        }

        private async Task HandleOpenActionAsync()
        {
            if (list.SelectedItems.Count == 0 || !(list.SelectedItems[0].Tag is FileEntry fe)) return;
            if (fe.IsDirectory)
            {
                await NavigateToAsync(fe.FullPath);
                SelectTreeNodeByPath(fe.FullPath);
            }
            else
            {
                var local = await PullFileToTempAsync(fe.FullPath);
                if (local != null)
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(local)
                        {
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Cannot open file: {ex.Message}", "Open", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        #endregion

        #region Drag & Drop

        private async void List_ItemDrag(object sender, ItemDragEventArgs e)
        {
            var items = new List<string>();
            foreach (ListViewItem it in list.SelectedItems)
            {
                if (it.Tag is FileEntry fe)
                {
                    var local = await PullFileOrFolderToTempAsync(fe.FullPath);
                    if (!string.IsNullOrEmpty(local)) items.Add(local);
                }
            }

            if (items.Count > 0)
                list.DoDragDrop(new DataObject(DataFormats.FileDrop, items.ToArray()), DragDropEffects.Copy | DragDropEffects.Move);
        }

        private void List_DragEnter(object sender, DragEventArgs e) =>
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? GetDragEffect(e) : DragDropEffects.None;

        private void List_DragOver(object sender, DragEventArgs e) =>
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? GetDragEffect(e) : DragDropEffects.None;

        private async void List_DragDrop(object sender, DragEventArgs e)
        {
            if (!(e.Data.GetData(DataFormats.FileDrop) is string[] files) || files.Length == 0) return;
            string target = tree.SelectedNode?.Tag as string ?? "/";
            foreach (var local in files)
            {
                try
                {
                    var dest = AdbFileManager.GetFileFullPath(target, Path.GetFileName(local));
                    if (Directory.Exists(local) || File.Exists(local))
                        await AdbFileManager.PushFromPcToAndroid(local, dest, DeviceSerialOption());
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Push failed: {ex.Message}", "Push", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            await NavigateToAsync(target);
        }

        private DragDropEffects GetDragEffect(DragEventArgs e)
        {
            if ((e.KeyState & 4) == 4) return DragDropEffects.Move; // SHIFT
            if ((e.KeyState & 8) == 8) return DragDropEffects.Copy;  // CTRL
            return DragDropEffects.Copy;
        }

        #endregion

        #region Context actions

        private async Task ContextOpenAsync() => await HandleOpenActionAsync();

        private async Task ContextPullAsync()
        {
            if (list.SelectedItems.Count == 0) return;
            using (var fbd = new FolderBrowserDialog { Description = "Select destination folder on PC" })
            {
                if (fbd.ShowDialog() != DialogResult.OK) return;
                foreach (ListViewItem it in list.SelectedItems)
                {
                    if (it.Tag is FileEntry fe)
                    {
                        try
                        {
                            await AdbFileManager.PullFromAndroidToPc(fe.FullPath, Path.Combine(fbd.SelectedPath, fe.Name), DeviceSerialOption());
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Pull failed for {fe.Name}: {ex.Message}", "Pull", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        private async Task ContextPushAsync()
        {
            var target = tree.SelectedNode?.Tag as string ?? "/";
            using (var ofd = new OpenFileDialog { Title = "Select file(s) to push", Multiselect = true })
            {
                if (ofd.ShowDialog() != DialogResult.OK) return;

                foreach (var f in ofd.FileNames)
                {
                    try
                    {
                        await AdbFileManager.PushFromPcToAndroid(f, AdbFileManager.GetFileFullPath(target, Path.GetFileName(f)), DeviceSerialOption());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Push failed for {Path.GetFileName(f)}: {ex.Message}", "Push", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                await NavigateToAsync(target);
            }
        }

        private async Task ContextRenameAsync()
        {
            if (list.SelectedItems.Count != 1 || !(list.SelectedItems[0].Tag is FileEntry fe)) return;

            var dlg = new InputBox("Rename", "New Name:", fe.Name);

            if (dlg.ShowDialog() != DialogResult.OK) return;

            var newName = dlg.Value.Trim();

            if (string.IsNullOrEmpty(newName) || newName == fe.Name) return;

            var parentPath = Path.GetDirectoryName(fe.FullPath)?.Replace("\\", "/") ?? "/";
            var dest = AdbFileManager.GetFileFullPath(parentPath, newName);

            try
            {
                await AdbFileManager.Rename(fe.FullPath, dest, DeviceSerialOption());
                await NavigateToAsync(parentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rename failed: {ex.Message}", "Rename", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task ContextDeleteAsync()
        {
            if (list.SelectedItems.Count == 0 ||
                MessageBox.Show("Delete selected items on device?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var currentPath = tree.SelectedNode?.Tag as string ?? "/";
            foreach (ListViewItem item in list.SelectedItems)
            {
                if (item.Tag is FileEntry fe)
                {
                    try
                    {
                        if (fe.IsDirectory)
                            await AdbFileManager.DeleteFolderRecursive(fe.FullPath, DeviceSerialOption());
                        else
                            await AdbFileManager.DeleteFile(fe.FullPath, DeviceSerialOption());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Delete failed for {fe.Name}: {ex.Message}", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            await NavigateToAsync(currentPath);
        }

        private async Task ContextChmodAsync()
        {
            if (list.SelectedItems.Count != 1 || !(list.SelectedItems[0].Tag is FileEntry fe)) return;

            var dlg = new InputBox("Chmod", "Mode (e.g. 755):", "755");

            if (dlg.ShowDialog() != DialogResult.OK)
                return;

            var parentPath = Path.GetDirectoryName(fe.FullPath)?.Replace("\\", "/") ?? "/";

            try
            {
                await AdbFileManager.Chmod(dlg.Value.Trim(), fe.FullPath, DeviceSerialOption());
                await NavigateToAsync(parentPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chmod failed: {ex.Message}", "Chmod", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ContextProperties()
        {
            if (list.SelectedItems.Count != 1 || !(list.SelectedItems[0].Tag is FileEntry fe)) return;
            var sb = new StringBuilder();
            sb.AppendLine($"Name: {fe.Name}");
            sb.AppendLine($"FullPath: {fe.FullPath}");
            sb.AppendLine($"IsDirectory: {fe.IsDirectory}");
            sb.AppendLine($"Size: {fe.Size}");
            sb.AppendLine($"Permissions: {fe.Permissions}");
            sb.AppendLine($"Owner: {fe.Owner}");
            sb.AppendLine($"Group: {fe.Group}");
            sb.AppendLine($"Modified: {fe.ModifiedTime}");
            sb.AppendLine("\nRaw ls output:");
            sb.AppendLine(fe.RawListing ?? "(not available)");
            MessageBox.Show(sb.ToString(), "Properties (raw)");
        }

        #endregion

        #region Pull helpers

        private string DeviceSerialOption() => string.IsNullOrWhiteSpace(DeviceSerial) ? null : DeviceSerial;
        private static string FormatSize(long b) =>
            b < 1024 ? $"{b} B" :
            (b < 1048576 ? $"{(b / 1024.0):0.0} KB" :
            (b < 1073741824 ? $"{(b / 1048576.0):0.0} MB" : $"{(b / 1073741824.0):0.0} GB"));

        private async Task<string> PullFileToTempAsync(string remoteFullPath)
        {
            try
            {
                var destDir = Path.Combine(tempPullRoot, Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(destDir);
                var localDest = Path.Combine(destDir, Path.GetFileName(remoteFullPath));

                await AdbFileManager.PullFromAndroidToPc(remoteFullPath, localDest, DeviceSerialOption());

                File.WriteAllText(localDest + ".remotepath", remoteFullPath);

                return localDest;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PullFileToTempAsync failed: {ex}");
                return null;
            }
        }

        private async Task<string> PullFileOrFolderToTempAsync(string remoteFullPath)
        {
            try
            {
                var destDir = Path.Combine(tempPullRoot, Guid.NewGuid().ToString("N"));

                Directory.CreateDirectory(destDir);

                var localDest = Path.Combine(destDir, Path.GetFileName(remoteFullPath.TrimEnd('/')));

                await AdbFileManager.PullFromAndroidToPc(remoteFullPath, localDest, DeviceSerialOption());

                File.WriteAllText(localDest + ".remotepath", remoteFullPath);

                return localDest;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PullFileOrFolderToTempAsync failed: {ex}");
                return null;
            }
        }

        #endregion

        #region Icon handling

        private string GetIconKeyForPath(string path, bool isDirectory)
        {
            if (isDirectory)
                return "folder_closed";

            string ext = Path.GetExtension(path)?.ToLower();

            if (string.IsNullOrEmpty(ext))
            {
                if (smallIcons.Images.ContainsKey("blank_file"))
                    return "blank_file";

                var (bmp, _) = GetSystemIcon("file.rc", false);
                if (bmp != null)
                {
                    smallIcons.Images.Add("blank_file", bmp);
                    return "blank_file";
                }

                return "file";
            }

            if (smallIcons.Images.ContainsKey(ext))
                return ext;

            var (iconBmp, _) = GetSystemIcon(path, false);
            if (iconBmp != null)
            {
                try
                {
                    smallIcons.Images.Add(ext, iconBmp);
                    return ext;
                }
                catch { }
            }

            return "file";
        }

        private (Bitmap small, Bitmap large) GetSystemIcon(string pathOrExt, bool isDirectory, bool isOpen = false)
        {
            try
            {
                var shinfo = new SHFILEINFO();
                uint flags = SHGFI_ICON | SHGFI_SMALLICON | SHGFI_USEFILEATTRIBUTES;
                if (isOpen) flags |= SHGFI_OPENICON;
                uint attr = isDirectory ? FILE_ATTRIBUTE_DIRECTORY : FILE_ATTRIBUTE_NORMAL;
                IntPtr h = SHGetFileInfo(pathOrExt, attr, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);
                if (shinfo.hIcon == IntPtr.Zero) return (null, null);
                using (var icon = Icon.FromHandle(shinfo.hIcon))
                {
                    var bmp = icon.ToBitmap();
                    DestroyIcon(shinfo.hIcon);
                    return (bmp, null);
                }
            }
            catch { return (null, null); }
        }

        #endregion

        #region Comparer & InputBox helpers

        internal class ListViewItemComparer : IComparer
        {
            private int col; private bool asc;
            public ListViewItemComparer(int column, bool ascending) { col = column; asc = ascending; }
            public int Compare(object x, object y)
            {
                if (!(x is ListViewItem a) || !(y is ListViewItem b)) return 0;
                string sa = a.SubItems[col].Text, sb = b.SubItems[col].Text;
                if (col == 2) { long na = ParseSize(sa), nb = ParseSize(sb); return asc ? na.CompareTo(nb) : nb.CompareTo(na); }
                return asc ? string.Compare(sa, sb, StringComparison.InvariantCultureIgnoreCase) : string.Compare(sb, sa, StringComparison.InvariantCultureIgnoreCase);
            }
            private static long ParseSize(string s)
            {
                if (string.IsNullOrEmpty(s)) return 0;
                try
                {
                    s = s.Trim().ToUpper();
                    double val = double.Parse(Regex.Match(s, @"[0-9]*\.?[0-9]+").Value, System.Globalization.CultureInfo.InvariantCulture);
                    if (s.EndsWith("KB")) return (long)(val * 1024);
                    if (s.EndsWith("MB")) return (long)(val * 1048576);
                    if (s.EndsWith("GB")) return (long)(val * 1073741824);
                    return (long)val;
                }
                catch { return 0; }
            }
        }

        internal class InputBox : Form
        {
            private TextBox txt;
            public string Value => txt.Text;

            public InputBox(string title, string prompt, string initial = "")
            {
                Text = title;
                Width = 480;
                Height = 160;
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;

                var mainPanel = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    Padding = new Padding(10)
                };

                mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                var lbl = new Label
                {
                    Text = prompt,
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    TextAlign = ContentAlignment.BottomLeft
                };

                txt = new TextBox
                {
                    Text = initial,
                    Dock = DockStyle.Fill
                };

                mainPanel.Controls.Add(lbl, 0, 0);
                mainPanel.Controls.Add(txt, 0, 1);

                var buttonPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 40,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(5)
                };

                var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };

                buttonPanel.Controls.Add(ok);
                buttonPanel.Controls.Add(cancel);

                Controls.Add(mainPanel);
                Controls.Add(buttonPanel);

                AcceptButton = ok;
                CancelButton = cancel;

                ActiveControl = txt;
            }
        }

        #endregion
    }
}
