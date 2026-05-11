using LuaClaims.ClassHelper;
using LuaClaims.Model.DataModel;
using LuaClaims.ViewModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace LuaClaims.View
{
    public partial class SendingMailWindow : Window
    {

        public SendingMailWindow(SendingMailVM viewModel)
        {
            InitializeComponent();
            this.DataContext = viewModel;
        }

        private void selectedTOValue_Changed(object sender, SelectionChangedEventArgs e)
        {
            

            if (ckhbTo.SelectedItem is UserMailList selectedGroup)
            {
                AppendEmails(txtTo, selectedGroup.Userlist);
            }
        }

        private void selectedCCValue_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (ckhbCC.SelectedItem is UserMailList selectedGroup)
            {
                AppendEmails(txtCC, selectedGroup.Userlist);
            }
        }
        private void AppendEmails(TextBox target, string newEmails)
        {
            if (string.IsNullOrWhiteSpace(newEmails)) return;
            target.Text = newEmails;

            //if (string.IsNullOrWhiteSpace(target.Text))
            //    target.Text = newEmails;
            //else
            //    target.Text = newEmails;
               // target.Text = target.Text.Trim().TrimEnd(';') + "; " + newEmails;
        }
        private void BtnLoadDataGrid_Click(object sender, RoutedEventArgs e)
        {
            // Находим MainWindow через Application
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow != null)
            {
                // Находим DataGrid в MainWindow (убедитесь, что x:Name="dataGrid")
                var grid = mainWindow.FindName("dataGrid") as DataGrid;

                if (grid != null && grid.Items.Count > 0)
                {
                    // Генерируем HTML
                    string htmlTable = MailHelperClass.ExportDataGridToHtml(grid);

                    // Записываем в VM
                    if (this.DataContext is SendingMailVM vm)
                    {
                        vm.MailMessageText = htmlTable;
                        // Синхронизируем с UI напрямую, если Binding не сработает сразу
                     //   txtBody.Text = htmlTable;
                    }
                }
                else
                {
                    MessageBox.Show("Немає даних для завантаження.");
                }
            }
        }

        private void BtnAttach_Click(object sender, RoutedEventArgs e)
        {

            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Multiselect = true;
            if (dlg.ShowDialog() == true)
            {
                if (this.DataContext is SendingMailVM vm)
                {
                    foreach (var file in dlg.FileNames)
                    {
                        if (!vm.AttachedFiles.Contains(file))
                        {
                            vm.AttachedFiles.Add(file);
                        
                        }
                    }
                }
            }
        }

        private void btnClearBody_Click(object sender, RoutedEventArgs e) => txtBody.Text = string.Empty;



        // Очистка
        private void btnClearAttach_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is SendingMailVM vm)
            {
                vm.AttachedFiles.Clear();
            }
        }

        private void SelectedSignValue_Changed(object sender, SelectionChangedEventArgs e)
        {


        }
    }
}
