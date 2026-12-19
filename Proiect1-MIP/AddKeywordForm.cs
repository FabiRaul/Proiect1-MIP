using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proiect1_MIP
{
    public partial class AddKeywordForm : Form
    {
        public AddKeywordForm()
        {
            InitializeComponent();
        }

        public string Keyword
        {
            get { return txtKeyword.Text.Trim(); }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string cuvant = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(cuvant))
            {
                MessageBox.Show("Cuvântul cheie nu poate fi gol.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (cuvant.Length > 64)
            {
                MessageBox.Show("Cuvântul cheie nu poate depăși 64 de caractere.", "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            } else
            {
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}
