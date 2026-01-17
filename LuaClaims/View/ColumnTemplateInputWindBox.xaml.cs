using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LuaClaims.Model.DataModel
{

    public partial class ColumnTemplateInputWindBox : Window
    {
        public string ResponseText => txtResponse.Text;

        public ColumnTemplateInputWindBox(string prompt, string defaultText = "")
        {
            InitializeComponent();
            lblPrompt.Text = prompt;
            txtResponse.Text = defaultText;
            txtResponse.Focus();
            txtResponse.SelectAll();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtResponse.Text))
            {
                MessageBox.Show("Будь ласка, введіть назву.");
                return;
            }
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void TxtResponse_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter) BtnOk_Click(sender, e);
        }
    }
}
