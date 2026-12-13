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
    }
}
