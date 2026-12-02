namespace FridaGui
{
    public partial class OptionsUi : Form
    {
        public OptionsUi()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            tree.MouseDown += (sender, args) => tree.SelectedNode = tree.GetNodeAt(args.X, args.Y);
        }

        private void LoadOptionForms<T>() where T : UserControl
        {
            var instance = Activator.CreateInstance<T>() as UserControl;
            instance.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(instance);
        }

        private void LoadOptions()
        {
            try
            {
                LoadOptionForms<OptionPath>();

                if (!File.Exists(Constants.OPTIONS_SETTING_FILE))
                    return;

                var setting = SettingOptions.Read();
                setting.ToControl(panelContainer);
            }
            catch (Exception ex)
            {
                Alert.Error(ex.GetAllMessages());
            }
        }

        private void tree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selectedNode = tree.SelectedNode;
            if (selectedNode == null) return;

            switch (selectedNode.Text)
            {
                case "Path":
                    var existing = panelContainer.Controls["OptionPath"];
                    if (existing != null)
                    {
                        existing.Dock = DockStyle.Fill;
                        existing.Show();
                        return;
                    }
                    break;
            }

            LoadOptions();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                var m = panelContainer.ToEntity<SettingOptions>();
                SettingOptions.Write(m);
                Close();
            }
            catch (Exception ex)
            {
                Alert.Error(ex.GetAllMessages());
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
