namespace Proiect1_MIP
{
    public partial class Form1 : Form
    {
        List<string> cuvinteInterzise = new List<string> { "six seven", "67", "rizz", "arma", "droguri", "floricica dansatoarea", "PSD", "calin georgescu", "arme" };
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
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

        private void adaugareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddKeywordForm adaugare = new AddKeywordForm();
            DialogResult result = adaugare.ShowDialog();
            if(result == DialogResult.OK)
            {
                string keyword = adaugare.Keyword;
                
                if(cuvinteInterzise.Contains(keyword.ToLower()))
                {
                    MessageBox.Show($"Cuvântul cheie '{keyword}' există deja în lista de cuvinte interzise.");
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        cuvinteInterzise.Add(keyword.ToLower());
                        MessageBox.Show($"Cuvântul cheie '{keyword}' a fost adăugat cu succes!");
                    }
                    else
                    {
                        MessageBox.Show("Cuvântul cheie introdus este gol sau invalid.");
                    }
                }
            }

        }

        private void vizualizareStergereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageKeywordsForm manageForm = new ManageKeywordsForm();
            manageForm.Keywords = cuvinteInterzise;
            DialogResult result = manageForm.ShowDialog();
        }
    }
}
