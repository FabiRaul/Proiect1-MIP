namespace Proiect1_MIP
{
    partial class ManageKeywordsForm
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
            lblKeywords = new Label();
            lstKeywords = new ListBox();
            btnDelete = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblKeywords
            // 
            lblKeywords.AutoSize = true;
            lblKeywords.Location = new Point(12, 9);
            lblKeywords.Name = "lblKeywords";
            lblKeywords.Size = new Size(163, 20);
            lblKeywords.TabIndex = 0;
            lblKeywords.Text = "Cuvinte cheie existente:";
            // 
            // lstKeywords
            // 
            lstKeywords.FormattingEnabled = true;
            lstKeywords.Location = new Point(12, 32);
            lstKeywords.Name = "lstKeywords";
            lstKeywords.Size = new Size(408, 224);
            lstKeywords.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(226, 262);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(326, 262);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 29);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // ManageKeywordsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(432, 303);
            Controls.Add(btnClose);
            Controls.Add(btnDelete);
            Controls.Add(lstKeywords);
            Controls.Add(lblKeywords);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageKeywordsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestionare cuvinte cheie";
            Load += ManageKeywordsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKeywords;
        private ListBox lstKeywords;
        private Button btnDelete;
        private Button btnClose;
    }
}