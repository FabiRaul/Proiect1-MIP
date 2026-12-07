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
            toolStrip1 = new ToolStrip();
            buttonBack = new ToolStripButton();
            buttonForward = new ToolStripButton();
            buttonHome = new ToolStripButton();
            buttonGo = new ToolStripButton();
            toolStripTextBox1 = new ToolStripTextBox();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { buttonBack, buttonForward, buttonHome, buttonGo, toolStripTextBox1 });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // buttonBack
            // 
            buttonBack.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonBack.Image = (Image)resources.GetObject("buttonBack.Image");
            buttonBack.ImageTransparentColor = Color.Magenta;
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(29, 24);
            buttonBack.Text = "toolStripButton1";
            // 
            // buttonForward
            // 
            buttonForward.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonForward.Image = (Image)resources.GetObject("buttonForward.Image");
            buttonForward.ImageTransparentColor = Color.Magenta;
            buttonForward.Name = "buttonForward";
            buttonForward.Size = new Size(29, 24);
            buttonForward.Text = "toolStripButton2";
            // 
            // buttonHome
            // 
            buttonHome.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonHome.Image = (Image)resources.GetObject("buttonHome.Image");
            buttonHome.ImageTransparentColor = Color.Magenta;
            buttonHome.Name = "buttonHome";
            buttonHome.Size = new Size(29, 24);
            buttonHome.Text = "toolStripButton3";
            // 
            // buttonGo
            // 
            buttonGo.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonGo.Image = (Image)resources.GetObject("buttonGo.Image");
            buttonGo.ImageTransparentColor = Color.Magenta;
            buttonGo.Name = "buttonGo";
            buttonGo.Size = new Size(29, 24);
            buttonGo.Text = "toolStripButton4";
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(100, 27);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Name = "Form1";
            Text = "Form1";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton buttonBack;
        private ToolStripButton buttonForward;
        private ToolStripButton buttonHome;
        private ToolStripButton buttonGo;
        private ToolStripTextBox toolStripTextBox1;
    }
}
