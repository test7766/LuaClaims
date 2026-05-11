using System.Windows;

namespace LuaClaims.View
{
    public partial class CustomMessageBoxYesNo : Window
    {
        public CustomMessageBoxYesNo(string message, string title, bool isWarning = false)
        {
            InitializeComponent();
            txtMessage.Text = message;
            txtTitle.Text = title;

            if (isWarning)
            {
                txtIcon.Text = "\uE7BA"; // Иконка предупреждения (Warning/Delete)
                txtIcon.Foreground = System.Windows.Media.Brushes.Red;
                btnOk.Background = System.Windows.Media.Brushes.Red;
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Статический метод, возвращающий результат выбора
        public static bool Show(string message, string title, bool isWarning = false)
        {
            var msg = new CustomMessageBoxYesNo(message, title, isWarning);
            msg.Owner = Application.Current.MainWindow;
            msg.WindowStartupLocation = WindowStartupLocation.CenterOwner;

            return msg.ShowDialog() ?? false;
        }
    }
}