using System;
using System.Windows.Forms;

namespace WikiApp.Forms
{
    public partial class ArticlePreviewForm : Form
    {
        private string title;
        private string content;

        public ArticlePreviewForm(string title, string content)
        {
            InitializeComponent();
            this.title = title;
            this.content = content;
            InitializeForm();
        }

        private void InitializeForm()
        {
            lblTitle.Text = title;
            txtContent.Text = content;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}