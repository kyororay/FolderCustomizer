using System;
using System.Windows.Forms;

namespace FolderCustomizer
{
    public partial class CommentDialog : Form
    {
        private string m_input_text = "";

        public string[] ComboBoxItems
        {
            set
            {
                comboBox1.Items.Clear();
                comboBox1.Items.AddRange(value);
            }
        }

        public string ComboBoxText
        {
            set { comboBox1.Text = value; }
        }

        public CommentDialog()
        {
            InitializeComponent();
        }

        private void BtnOKClick(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            m_input_text = this.comboBox1.Text;
            this.Close();
        }

        private void BtnCancelClick(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public string GetInputText()
        {
            return m_input_text;
        }

        private void Dialog_Load(object sender, EventArgs e)
        {
            this.comboBox1.Select();
        }
    }
}
