using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proiect1_MIP
{
    public partial class ManageKeywordsForm : Form
    {
        public ManageKeywordsForm()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> Keywords { get; set; } = new List<string>();

        private void ManageKeywordsForm_Load(object sender, EventArgs e)
        {
            lstKeywords.Items.Clear();
            foreach (string keyword in Keywords)
            {
                lstKeywords.Items.Add(keyword);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int validare = lstKeywords.SelectedIndex;
            if(validare == -1)
            {
                MessageBox.Show("Selectati un cuvant cheie pentru a-l sterge!");
                return;
            }
            else
            {
                var confirmare = MessageBox.Show("Sunteti sigur ca doriti sa stergeti cuvantul cheie selectat?", " YES / NO", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                
                if(confirmare == DialogResult.Yes)
                {
                    string? selectedKeyword = lstKeywords.SelectedItem as string;
                    if (selectedKeyword != null)
                    {
                        Keywords.Remove(selectedKeyword);
                        lstKeywords.Items.Remove(selectedKeyword);
                    }
                }
                
            }
        }
    }
}
