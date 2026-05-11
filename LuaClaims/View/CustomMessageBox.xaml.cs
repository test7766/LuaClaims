using System.Windows;

namespace LuaClaims.View
{
    public partial class CustomMessageBox : Window
    {
        public CustomMessageBox(string message, string title)
        {
            InitializeComponent();
            txtMessage.Text = message;
            txtTitle.Text = title;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        // Статический метод для удобного вызова
        public static void Show(string message, string title, double? left = null, double? top = null)
        {
            var msg = new CustomMessageBox(message, title);

            // Если координаты переданы, устанавливаем их
            if (left.HasValue && top.HasValue)
            {
                msg.Left = left.Value;
                msg.Top = top.Value;
            }
            else
            {
                // Если нет — центрируем по главному окну
                msg.Owner = Application.Current.MainWindow;
                msg.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }

            msg.ShowDialog();
        }

        public static void ShowCentered(string message, string title)
        {
            var msg = new CustomMessageBox(message, title);
            var mainWin = Application.Current.MainWindow;

            if (mainWin != null)
            {
                // Сначала нужно заставить WPF рассчитать размеры окна (SizeToContent)
                msg.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double msgWidth = msg.DesiredSize.Width;
                double msgHeight = msg.DesiredSize.Height;

                // Вычисляем координаты центра
                msg.Left = mainWin.Left + (mainWin.ActualWidth - msgWidth) / 2;
                msg.Top = mainWin.Top + (mainWin.ActualHeight - msgHeight) / 2;
            }

            msg.ShowDialog();
        }


    }
}