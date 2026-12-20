using Microsoft.Data.Sqlite;
using Proiect1_MIP.Data;

namespace Proiect1_MIP
{
    public partial class Form1 : Form
    {
        List<string> cuvinteInterzise = new List<string> {};
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        { 
            try
            {
                var repository = KeywordRepository.Instance;
                await repository.InitializeAsync();
                cuvinteInterzise = await repository.GetAllAsync();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show("Eroare la accesarea bazei de date", ex.Message);
                return;
            }

            await webView.EnsureCoreWebView2Async();
            webView.CoreWebView2.NavigationCompleted += WebView_NavigationCompleted;
            webView.CoreWebView2.NavigationStarting += WebView_NavigationStarting;
            webView.CoreWebView2.Navigate(HomeUrl);
        }

        private void WebView_NavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            txtAddress.Text = webView.Source.ToString();
            btnBack.Enabled = webView.CoreWebView2.CanGoBack;
            btnForward.Enabled = webView.CoreWebView2.CanGoForward;
        }

        private void WebView_NavigationStarting(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs e)
        {
            string url = e.Uri.ToLower();
            foreach (string cuvant in cuvinteInterzise)
            {
                if (url.Contains(cuvant))
                {
                    e.Cancel = true;
                    MessageBox.Show("Accesul la această pagină este interzis!");
                    webView.CoreWebView2.Navigate(HomeUrl);
                    break;
                }
            }
        }


        string HomeUrl = "https://fabiraul.github.io/salut/";

        private void btnGo_Click(object sender, EventArgs e)
        {
            string textIntrodus = txtAddress.Text.Trim();
            if (string.IsNullOrWhiteSpace(textIntrodus))
            {
                MessageBox.Show("Introduceti o adresa URL valida!");
                return;
            }
            else if (!textIntrodus.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !textIntrodus.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                textIntrodus = "https://" + textIntrodus;
            }
            bool valid = Uri.TryCreate(textIntrodus, UriKind.Absolute, out Uri? uriResult);

            if (!valid || uriResult == null || uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps)
            {
                MessageBox.Show("Introduceti o adresa URL valida!");
                return;
            }

            webView.CoreWebView2.Navigate(textIntrodus);
        }

        private void txtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGo.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            bool goBack = webView.CoreWebView2.CanGoBack;
            if (goBack)
            {
                webView.CoreWebView2.GoBack();
            }
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            bool goForward = webView.CoreWebView2.CanGoForward;
            if (goForward)
            {
                webView.CoreWebView2.GoForward();
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            webView.CoreWebView2.Navigate(HomeUrl);
        }


        private async void adaugareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddKeywordForm adaugare = new AddKeywordForm();

            DialogResult result = adaugare.ShowDialog();

            if (result == DialogResult.OK)
            {
                string keyword = adaugare.Keyword;

                try
                {
                    var repository = KeywordRepository.Instance;

                    bool adaugat = await repository.AddAsync(keyword);

                    if (adaugat)
                    {
                        cuvinteInterzise = await repository.GetAllAsync();

                        MessageBox.Show(
                            $"Cuvântul cheie '{keyword}' a fost adăugat cu succes!",
                            "Succes",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Cuvântul cheie '{keyword}' există deja!",
                            "Atenție",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
                catch (SqliteException ex)
                {
                    MessageBox.Show(
                        "Eroare la adăugarea cuvântului în baza de date:\n" + ex.Message,
                        "Eroare SQLite",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }


        private async void vizualizareStergereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var repository = KeywordRepository.Instance;
                cuvinteInterzise = await repository.GetAllAsync();
                using (ManageKeywordsForm manageForm = new ManageKeywordsForm())
                {
                    manageForm.Keywords = new List<string>(cuvinteInterzise);
                    manageForm.ShowDialog(this);
                }
                cuvinteInterzise = await repository.GetAllAsync();
            }
            catch (SqliteException ex)
            {
                MessageBox.Show(
                    "Eroare la gestionarea cuvintelor-cheie:\n" + ex.Message,
                    "Eroare SQLitee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }
        }
    }
}
