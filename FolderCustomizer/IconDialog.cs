using System;
using System.Text;
using System.Windows.Forms;

namespace FolderCustomizer
{
    public partial class IconDialog : Form
    {
        private string m_icon_path = "";

        public IconDialog()
        {
            InitializeComponent();
        }

        private void BtnRefClick(object sender, EventArgs e)
        {
            var path = new StringBuilder(Environment.GetFolderPath(Environment.SpecialFolder.System) + "\\SHELL32.dll", 260);
            int icon_index = 0;
            var result = Win32Api.PickIconDlg(this.Handle, path, path.Capacity, ref icon_index);
            if (!result)
                return;
            m_icon_path = path.ToString() + "," + icon_index.ToString();
        }

        private void BtnOKClick(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        public string GetIconPath()
        {
            return m_icon_path;
        }

        private void IconDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
