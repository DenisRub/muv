using System.Windows.Forms;

namespace WikiApp.Forms
{
    partial class ArticleCompareForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ArticleCompareForm));
            this.lblVersion1 = new System.Windows.Forms.Label();
            this.lblVersion2 = new System.Windows.Forms.Label();
            this.txtContent1 = new System.Windows.Forms.TextBox();
            this.txtContent2 = new System.Windows.Forms.TextBox();
            this.lblChanges = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblVersion1
            // 
            this.lblVersion1.AutoSize = true;
            this.lblVersion1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVersion1.Location = new System.Drawing.Point(23, 21);
            this.lblVersion1.Name = "lblVersion1";
            this.lblVersion1.Size = new System.Drawing.Size(74, 20);
            this.lblVersion1.TabIndex = 0;
            this.lblVersion1.Text = "Версия 1";
            // 
            // lblVersion2
            // 
            this.lblVersion2.AutoSize = true;
            this.lblVersion2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVersion2.Location = new System.Drawing.Point(480, 21);
            this.lblVersion2.Name = "lblVersion2";
            this.lblVersion2.Size = new System.Drawing.Size(74, 20);
            this.lblVersion2.TabIndex = 1;
            this.lblVersion2.Text = "Версия 2";
            // 
            // txtContent1
            // 
            this.txtContent1.BackColor = System.Drawing.Color.White;
            this.txtContent1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContent1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContent1.Location = new System.Drawing.Point(23, 53);
            this.txtContent1.Multiline = true;
            this.txtContent1.Name = "txtContent1";
            this.txtContent1.ReadOnly = true;
            this.txtContent1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent1.Size = new System.Drawing.Size(434, 320);
            this.txtContent1.TabIndex = 2;
            // 
            // txtContent2
            // 
            this.txtContent2.BackColor = System.Drawing.Color.White;
            this.txtContent2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContent2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtContent2.Location = new System.Drawing.Point(480, 53);
            this.txtContent2.Multiline = true;
            this.txtContent2.Name = "txtContent2";
            this.txtContent2.ReadOnly = true;
            this.txtContent2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent2.Size = new System.Drawing.Size(434, 320);
            this.txtContent2.TabIndex = 3;
            // 
            // lblChanges
            // 
            this.lblChanges.AutoSize = true;
            this.lblChanges.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChanges.Location = new System.Drawing.Point(23, 395);
            this.lblChanges.Name = "lblChanges";
            this.lblChanges.Size = new System.Drawing.Size(59, 23);
            this.lblChanges.TabIndex = 4;
            this.lblChanges.Text = "label1";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(800, 448);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 32);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ArticleCompareForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(928, 491);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblChanges);
            this.Controls.Add(this.txtContent2);
            this.Controls.Add(this.txtContent1);
            this.Controls.Add(this.lblVersion2);
            this.Controls.Add(this.lblVersion1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(946, 538);
            this.MinimumSize = new System.Drawing.Size(946, 538);
            this.Name = "ArticleCompareForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Сравнение версий";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblVersion1;
        private Label lblVersion2;
        private TextBox txtContent1;
        private TextBox txtContent2;
        private Label lblChanges;
        private Button btnClose;
    }
}