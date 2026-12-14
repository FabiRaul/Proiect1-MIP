namespace Proiect1_MIP
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            btnBack = new ToolStripButton();
            btnForward = new ToolStripButton();
            btnHome = new ToolStripButton();
            txtAddress = new ToolStripTextBox();
            btnGo = new ToolStripButton();
            toolStrip1 = new ToolStrip();
            menuStrip1 = new MenuStrip();
            cuvinteCheieToolStripMenuItem = new ToolStripMenuItem();
            vizualizareStergereToolStripMenuItem = new ToolStripMenuItem();
            adaugareToolStripMenuItem = new ToolStripMenuItem();
            topBarPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            topBarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.BackColor = Color.Black;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.ForeColor = SystemColors.ButtonHighlight;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(999, 673);
            webView.TabIndex = 1;
            webView.TabStop = false;
            webView.ZoomFactor = 1D;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.White;
            btnBack.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.FromArgb(0, 192, 192);
            btnBack.Image = (Image)resources.GetObject("btnBack.Image");
            btnBack.ImageTransparentColor = Color.Magenta;
            btnBack.Margin = new Padding(5, 1, 5, 2);
            btnBack.Name = "btnBack";
            btnBack.Padding = new Padding(10, 0, 0, 10);
            btnBack.Size = new Size(73, 34);
            btnBack.Text = "Back";
            btnBack.Click += btnBack_Click;
            // 
            // btnForward
            // 
            btnForward.BackColor = Color.White;
            btnForward.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnForward.ForeColor = Color.FromArgb(0, 192, 192);
            btnForward.Image = (Image)resources.GetObject("btnForward.Image");
            btnForward.ImageTransparentColor = Color.Magenta;
            btnForward.Margin = new Padding(5, 1, 5, 2);
            btnForward.Name = "btnForward";
            btnForward.Size = new Size(84, 34);
            btnForward.Text = "Forward";
            btnForward.Click += btnForward_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.White;
            btnHome.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.FromArgb(0, 192, 192);
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageTransparentColor = Color.Magenta;
            btnHome.Margin = new Padding(5, 1, 5, 2);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(69, 34);
            btnHome.Text = "Home";
            btnHome.Click += btnHome_Click;
            // 
            // txtAddress
            // 
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(400, 37);
            txtAddress.ToolTipText = "Introdu adresa web...";
            txtAddress.KeyDown += txtAddress_KeyDown;
            // 
            // btnGo
            // 
            btnGo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnGo.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGo.ForeColor = Color.FromArgb(0, 192, 192);
            btnGo.ImageTransparentColor = Color.Magenta;
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(29, 34);
            btnGo.Text = "GO";
            btnGo.Click += btnGo_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.BackColor = Color.Black;
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnBack, btnForward, btnHome, txtAddress, btnGo });
            toolStrip1.Location = new Point(171, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(30, 20, 200, 20);
            toolStrip1.Size = new Size(919, 77);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Black;
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cuvinteCheieToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(30, 25, 0, 23);
            menuStrip1.Size = new Size(171, 75);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // cuvinteCheieToolStripMenuItem
            // 
            cuvinteCheieToolStripMenuItem.BackColor = Color.White;
            cuvinteCheieToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { vizualizareStergereToolStripMenuItem, adaugareToolStripMenuItem });
            cuvinteCheieToolStripMenuItem.Font = new Font("Impact", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cuvinteCheieToolStripMenuItem.ForeColor = Color.FromArgb(0, 192, 192);
            cuvinteCheieToolStripMenuItem.Image = (Image)resources.GetObject("cuvinteCheieToolStripMenuItem.Image");
            cuvinteCheieToolStripMenuItem.Margin = new Padding(5, 1, 5, 2);
            cuvinteCheieToolStripMenuItem.Name = "cuvinteCheieToolStripMenuItem";
            cuvinteCheieToolStripMenuItem.Size = new Size(129, 24);
            cuvinteCheieToolStripMenuItem.Text = "Cuvinte cheie";
            // 
            // vizualizareStergereToolStripMenuItem
            // 
            vizualizareStergereToolStripMenuItem.Image = (Image)resources.GetObject("vizualizareStergereToolStripMenuItem.Image");
            vizualizareStergereToolStripMenuItem.Name = "vizualizareStergereToolStripMenuItem";
            vizualizareStergereToolStripMenuItem.Size = new Size(225, 26);
            vizualizareStergereToolStripMenuItem.Text = "Vizualizare / Stergere";
            vizualizareStergereToolStripMenuItem.Click += vizualizareStergereToolStripMenuItem_Click;
            // 
            // adaugareToolStripMenuItem
            // 
            adaugareToolStripMenuItem.Image = (Image)resources.GetObject("adaugareToolStripMenuItem.Image");
            adaugareToolStripMenuItem.Name = "adaugareToolStripMenuItem";
            adaugareToolStripMenuItem.Size = new Size(225, 26);
            adaugareToolStripMenuItem.Text = "Adaugare";
            adaugareToolStripMenuItem.Click += adaugareToolStripMenuItem_Click;
            // 
            // topBarPanel
            // 
            topBarPanel.AutoSize = true;
            topBarPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            topBarPanel.Controls.Add(menuStrip1);
            topBarPanel.Controls.Add(toolStrip1);
            topBarPanel.Dock = DockStyle.Top;
            topBarPanel.Location = new Point(0, 0);
            topBarPanel.Name = "topBarPanel";
            topBarPanel.Size = new Size(999, 77);
            topBarPanel.TabIndex = 3;
            topBarPanel.WrapContents = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGray;
            ClientSize = new Size(999, 673);
            Controls.Add(topBarPanel);
            Controls.Add(webView);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fabritzioSEARCH";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            topBarPanel.ResumeLayout(false);
            topBarPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private ToolStripButton btnBack;
        private ToolStripButton btnForward;
        private ToolStripButton btnHome;
        private ToolStripTextBox txtAddress;
        private ToolStripButton btnGo;
        private ToolStrip toolStrip1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem cuvinteCheieToolStripMenuItem;
        private ToolStripMenuItem vizualizareStergereToolStripMenuItem;
        private ToolStripMenuItem adaugareToolStripMenuItem;
        private FlowLayoutPanel topBarPanel;
    }
}
