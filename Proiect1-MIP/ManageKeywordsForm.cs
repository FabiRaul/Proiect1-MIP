using Microsoft.Data.Sqlite;
using Proiect1_MIP.Data;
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


        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstKeywords.SelectedItem == null)
            {
                MessageBox.Show("Selectati un cuvant cheie pentru stergere!");
                return;
            }

            string selectedKeyword = lstKeywords.SelectedItem.ToString()!;

            DialogResult confirmare = MessageBox.Show(
                "Sunteti sigur ca doriti sa stergeti cuvantul selectat?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmare != DialogResult.Yes)
                return;

            try
            {
                var repository = KeywordRepository.Instance;

                bool sters = await repository.DeleteAsync(selectedKeyword);

                if (sters)
                {
                    Keywords.RemoveAll(k =>
                        string.Equals(k, selectedKeyword,
                        StringComparison.OrdinalIgnoreCase));

                    lstKeywords.Items.Remove(selectedKeyword);

                    MessageBox.Show(
                        $"Cuvantul '{selectedKeyword}' a fost sters cu succes!",
                        "Succes",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show("Cuvantul nu a fost gasit in baza de date.");
                }
            }
            catch (SqliteException ex)
            {
                MessageBox.Show(
                    "Eroare la stergerea din baza de date:\n" + ex.Message,
                    "Eroare SQLite",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
