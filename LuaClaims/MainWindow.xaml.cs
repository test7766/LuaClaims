using LuaClaims.ClassHelper;
using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using LuaClaims.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LuaClaims
{

    public partial class MainWindow : Window
    {
        public static List<string> headers = new List<string>();



        public MainWindow(MainViewModel viewModel)
        {
      

            InitializeComponent();

            // Устанавливаем контекст данных
            this.DataContext = viewModel;

            if (dataGrid.ItemsSource == null)
            {
                //метод добавления колонок из ресурсов
                MainWindowHelper.ConfigureDataGridColumns(dataGrid, this, "mssqlGrig", headers);
                MainWindowHelper.ConfigureDataGridColumns(dataGridBigQuery, this, "BQGrig", headers);


            }
            viewModel.RequestApplyTemplate += OnApplyTemplate;
        }



        private void OnApplyTemplate(List<string> latinColumnNames)
        {
            if (latinColumnNames == null || !latinColumnNames.Any()) return;
            foreach (var column in dataGrid.Columns)
            {
                // Определяем техническое имя колонки (латиницу)
                string propertyName = "";
                if (column is DataGridTextColumn textCol && textCol.Binding is Binding b)
                    propertyName = b.Path.Path;
                else if (!string.IsNullOrEmpty(column.SortMemberPath))
                    propertyName = column.SortMemberPath;
                // Если имя колонки есть в списке шаблона — показываем, иначе скрываем
                column.Visibility = latinColumnNames.Contains(propertyName)
                                    ? Visibility.Visible
                                    : Visibility.Collapsed;
            }
        }


       ///сортррваный список колонок не удалять!!!!
        //private void OnApplyTemplate(List<string> latinColumnNames)
        //{
        //    if (latinColumnNames == null || !latinColumnNames.Any()) return;

        //    // Сначала скрываем все колонки
        //    foreach (var col in dataGrid.Columns)
        //    {
        //        col.Visibility = Visibility.Collapsed;
        //    }

        //    // Проходим строго по списку имен в шаблоне
        //    for (int i = 0; i < latinColumnNames.Count; i++)
        //    {
        //        string targetName = latinColumnNames[i];

        //        // Ищем соответствующую колонку в DataGrid
        //        var column = dataGrid.Columns.FirstOrDefault(col =>
        //        {
        //            if (col is DataGridTextColumn textCol && textCol.Binding is Binding b)
        //                return b.Path.Path == targetName;

        //            return col.SortMemberPath == targetName;
        //        });

        //        if (column != null)
        //        {
        //            // Делаем колонку видимой
        //            column.Visibility = Visibility.Visible;

        //            // Устанавливаем её порядковый номер согласно индексу в списке
        //            // Важно: DisplayIndex не может быть больше, чем количество ВИДИМЫХ колонок минус 1, 
        //            // но WPF обычно корректирует это сам, если устанавливать индексы последовательно.
        //            column.DisplayIndex = i;
        //        }
        //    }
        //}




        private void MenuConfig_Click(object sender, RoutedEventArgs e)
        {

        }
        public string localDbPath = string.Empty;
        public string tableName = string.Empty;
        private void MenuFilter_Click(object sender, RoutedEventArgs e)
        {
            // 1. Получаем окно из DI контейнера
            var filterWindow = App.Host.Services.GetRequiredService<ColumnsTemplate>();
            var filterVm = filterWindow.DataContext as ColumnsTemplateVM;

            if (filterVm != null)
            {
                // 2. Создаем именованный обработчик (чтобы его можно было удалить)
                // Используем Func<Task>, так как событие асинхронное
                Func<Task> handler = null;
                handler = async () =>
                {
                    if (this.DataContext is MainViewModel mainVm)
                    {
                        await mainVm.LoadTemplatesAsync();
                    }
                };

                // 3. Подписываемся на событие изменений в шаблонах
                filterVm.TemplateChanged += handler;

                // 4. Настраиваем и открываем окно
                filterWindow.Owner = this;
                filterWindow.ShowDialog();

                // 5. ВАЖНО: После закрытия окна (ShowDialog завершился) отписываемся.
                // Это предотвратит повторные вызовы LoadTemplatesAsync при следующем открытии окна.
                filterVm.TemplateChanged -= handler;
            }
        }

        private void MenuSendEmain_Click(object sender, RoutedEventArgs e)
        {

            var _sendingMailWindow = App.Host.Services.GetRequiredService<SendingMailWindow>();
            var _sendingMailVM = (SendingMailVM)_sendingMailWindow.DataContext;


            if (_sendingMailVM != null) 
            {
                // Создаем именованный обработчик, чтобы можно было отписаться
                Func<Task> handler2 = null;
                handler2 = async () =>
                {
                    if (this.DataContext is MainViewModel mainVm)
                    {
                        await mainVm.LoadTemplatesAsync();
                    }
                };

                _sendingMailVM.SendingMailVMTemChanged += handler2;
                _sendingMailWindow.Owner = this;
                _sendingMailWindow.ShowDialog();
                _sendingMailVM.SendingMailVMTemChanged -= handler2;
            }
   

        }

        private void SignConfig_Click(object sender, RoutedEventArgs e)
        {
            var _mailSignWindow = App.Host.Services.GetRequiredService<MailSignWindow>();
            var _mailSignVM = (MailSignVM)_mailSignWindow.DataContext;


            if (_mailSignVM != null)
            {
                // Создаем именованный обработчик, чтобы можно было отписаться
                Func<Task> handler3 = null;
                handler3 = async () =>
                {
                    if (this.DataContext is MainViewModel mainVm)
                    {
                        await mainVm.LoadTemplatesAsync();
                    }
                };

                _mailSignVM.MilSignVMChanged += handler3;
                _mailSignWindow.Owner = this;
                _mailSignWindow.ShowDialog();
                _mailSignVM.MilSignVMChanged -= handler3;
            }
        }

        private void UserMailList_Click(object sender, RoutedEventArgs e)
        {
            var _userMailListWindow = App.Host.Services.GetRequiredService<UserMailListWindow>();
            var _userMailListVM = (UserMailListVM)_userMailListWindow.DataContext;


            if (_userMailListVM != null)
            {
                // Создаем именованный обработчик, чтобы можно было отписаться
                Func<Task> handler3 = null;
                handler3 = async () =>
                {
                    if (this.DataContext is MainViewModel mainVm)
                    {
                        await mainVm.LoadTemplatesAsync();
                    }
                };

                _userMailListVM.UserMailListVMChanged += handler3;
                _userMailListWindow.Owner = this;
                _userMailListWindow.ShowDialog();
                _userMailListVM.UserMailListVMChanged -= handler3;
            }
        }





        private void Menu_Information(object sender, RoutedEventArgs e)
        {

        }

   





        private void BtnResetColumn_Click(object sender, RoutedEventArgs e)
        {
            // 1. Сбрасываем выбранный шаблон во ViewModel
            if (this.DataContext is MainViewModel viewModel)
            {
                viewModel.SelectedTemplate = null;
            }

            // 2. Отображаем все колонки в DataGrid
            foreach (var column in dataGrid.Columns)
            {
                column.Visibility = Visibility.Visible;
            }
        }





        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is MainViewModel vm)
            {
                // 1. Обновляем список текущих видимых колонок
                vm.CurrentVisibleColumns = dataGrid.Columns
                    .Where(c => c.Visibility == Visibility.Visible)
                    .Select(c =>
                    {
                        if (c is DataGridTextColumn textCol && textCol.Binding is Binding b)
                            return b.Path.Path;
                        return c.SortMemberPath;
                    })
                    .Where(name => !string.IsNullOrEmpty(name))
                    .ToList();

                // 2. Запускаем фильтрацию
                vm.FilterData(txtSearch.Text);
            }
        }






        private void filterChbClickAll(object sender, RoutedEventArgs e)
        {
            if (chkbFiltrAll.IsChecked.Value)
            {
                chkbFiltrEmpty.IsChecked = true;
                chkbFiltrBrak.IsChecked = true;
                chkbFiltrNadlishok.IsChecked = true;
                chkbFiltrNestacha.IsChecked = true;
            }
            else
            {
                chkbFiltrEmpty.IsChecked = false;
                chkbFiltrBrak.IsChecked = false;
                chkbFiltrNadlishok.IsChecked = false;
                chkbFiltrNestacha.IsChecked = false;
            }
        }

        private void KeyDownEnter_click(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                btnConfirmFilter_Click(sender, e);
        }


        private void btnConfirmFilter_Click(object sender, RoutedEventArgs e)
        {

            if (this.DataContext is MainViewModel vm)
            {
                // 1. Собираем выбранные типы рекламаций
                List<string> selectedTypes = new List<string>();

                if (chkbFiltrEmpty.IsChecked == true) selectedTypes.Add("порожні");
                if (chkbFiltrBrak.IsChecked == true) selectedTypes.Add("брак");
                if (chkbFiltrNadlishok.IsChecked == true) selectedTypes.Add("надлишок");
                if (chkbFiltrNestacha.IsChecked == true) selectedTypes.Add("нестача");

                // 2. Данные строк и дат
                int rowCount = numSelector.Value ?? 0;
                DateTime? start = datastart.SelectedDate;
                DateTime? end = datastop.SelectedDate;
                bool isShipmentDate = Vidvantazhennya.IsChecked == true;

                // Валидация дат
                if (start.HasValue && end.HasValue && start > end)
                {
                   // MessageBox.Show("Початкова дата не може бути більшою за кінцеву.");
                    CustomMessageBox.ShowCentered("Початкова дата не може бути більшою за кінцеву!!!", "УВАГА⚠️");
                    return;
                }

                // Вызов фильтра
                vm.ApplyComplexFilter(rowCount, start, end, isShipmentDate, selectedTypes);
            }
        }

        private void btnResetFilter_Click(object sender, RoutedEventArgs e)
        {
            // Сброс UI элементов
            numSelector.Value = 0; // или ваше дефолтное значение
            datastart.SelectedDate = null;
            datastop.SelectedDate = DateTime.Today;
            Vidvantazhennya.IsChecked = true;

            chkbFiltrAll.IsChecked = true;
            filterChbClickAll(null, null); // Выделяем все типы

            // Сброс во ViewModel (показать всё из кэша)
            if (this.DataContext is MainViewModel vm)
            {
                vm.UpdateRowsCount(); // Возврат к базовому виду
            }
        }


        //delete Rows Cells
        private void DataGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete && this.DataContext is MainViewModel viewModel)
            {
                MainWindowHelper.DeleteCellsRows(sender, e, viewModel, (DataGrid)sender);
            }
        }




        /// видиление строки, двойной клик, ctr + click
        private void dataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e) => MainWindowHelper.DataGridRowSelection(sender, e);



        //вставка из контекстного меню
        //private void ContextMenuComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    var comboBox = sender as ComboBox;
        //    if (comboBox == null || comboBox.SelectedItem == null) return;
        //    // Находим ContextMenu, в котором находится наш ComboBox
        //    var contextMenu = UiHelper.FindAncestor<ContextMenu>(comboBox);
        //    if (contextMenu == null) return;
        //    // Получаем ячейку, для которой было вызвано меню (это PlacementTarget)
        //    var cell = contextMenu.PlacementTarget as DataGridCell;
        //    if (cell == null) return;
        //    // Получаем объект данных (MyRowModel) для всей строки
        //    var targetItem = cell.DataContext as OrderModel;
        //    if (targetItem == null) return;
        //    // --- ГЛАВНОЕ ИЗМЕНЕНИЕ ---
        //    // Получаем информацию о колонке, по которой кликнули
        //    var column = cell.Column as DataGridBoundColumn;
        //    if (column == null || column.IsReadOnly) return; // Пропускаем нередактируемые колонки
        //                                                     // Извлекаем имя свойства из Binding'а этой колонки
        //    string propertyName = (column.Binding as Binding)?.Path.Path;
        //    // --- КОНЕЦ ИЗМЕНЕНИЯ ---
        //    if (string.IsNullOrEmpty(propertyName)) return;
        //    var propInfo = targetItem.GetType().GetProperty(propertyName);
        //    if (propInfo != null && propInfo.CanWrite)
        //    {
        //        // Получаем выбранное значение (в вашем случае это ComboBoxItem)
        //        string? selectedValue = string.Empty;
        //        if (comboBox.SelectedItem is ComboBoxItem selectedItem)
        //        {
        //            selectedValue = selectedItem.Content.ToString();
        //        }
        //        else // На случай, если ItemsSource - это просто список строк
        //        {
        //            selectedValue = comboBox.SelectedItem.ToString();
        //        }

        //        // Безопасно конвертируем и устанавливаем значение
        //        object convertedValue = SafeConvertValue(selectedValue, propInfo.PropertyType);
        //        propInfo.SetValue(targetItem, convertedValue);

        //        contextMenu.IsOpen = false; // Закрываем меню после выбора
        //    }

        //}



        private void ContextMenuComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = sender as ComboBox;
            // Если ничего не выбрано (например, при сбросе в -1), выходим
            if (comboBox == null || comboBox.SelectedItem == null) return;

            var contextMenu = UiHelper.FindAncestor<ContextMenu>(comboBox);
            if (contextMenu == null) return;

            var cell = contextMenu.PlacementTarget as DataGridCell;
            if (cell == null) return;

            var targetItem = cell.DataContext as OrderModel;
            if (targetItem == null) return;

            var column = cell.Column as DataGridBoundColumn;
            if (column == null || column.IsReadOnly) return;

            string propertyName = (column.Binding as Binding)?.Path.Path;
            if (string.IsNullOrEmpty(propertyName)) return;

            var propInfo = targetItem.GetType().GetProperty(propertyName);
            if (propInfo != null && propInfo.CanWrite)
            {
                string? selectedValue = string.Empty;
                if (comboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    selectedValue = selectedItem.Content.ToString();
                }
                else
                {
                    selectedValue = comboBox.SelectedItem.ToString();
                }

                // 1. Устанавливаем значение в модель данных
                object convertedValue = SafeConvertValue(selectedValue, propInfo.PropertyType);
                propInfo.SetValue(targetItem, convertedValue);

                // 2. ГЛАВНОЕ: Сбрасываем ComboBox в начальное состояние
                // Используем Dispatcher, чтобы сброс произошел после завершения текущего события
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    comboBox.SelectedIndex = -1;
                }));

                // 3. Закрываем контекстное меню
                contextMenu.IsOpen = false;
            }
        }








        private object SafeConvertValue(string value, Type targetType)
        {
            try
            {
                Type underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (string.IsNullOrWhiteSpace(value))
                {
                    return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
                }
                return Convert.ChangeType(value, underlyingType);
            }
            catch
            {
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
            }
        }

    
   

    

        private void ClearGrig_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is MainViewModel viewModel)
            {
                viewModel.OrdersBQ.Clear();
                MessageBox.Show("Очищено", "INFO", MessageBoxButton.OK, MessageBoxImage.Information);
                CustomMessageBox.ShowCentered("Очищено", "УВАГА⚠️");
            }
        }

        private void ClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtOrderSearch.Text = null;
            txtArticleSearch.Text = null;
        }


        //CopyPast
        private void DataGrid_KeyDown(object sender, KeyEventArgs e) => MainWindowHelper.HandleDataGridCopyPaste(sender, e);

        private void datastop_Loaded(object sender, RoutedEventArgs e) => (sender as DatePicker).SelectedDate = DateTime.Today;


     
        private void Export_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Items.Count <= 1)
            {
              //  MessageBox.Show("Немає даних для експорту.");
                CustomMessageBox.ShowCentered("Немає даних для експорту.", "УВАГА⚠️");
                return;
            }

            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                // Добавляем выбор двух форматов
                Filter = "Excel Workbook (*.xlsx)|*.xlsx|CSV (Comma delimited) (*.csv)|*.csv",
                FileName = $"Export_{DateTime.Now:yyyyMMdd_HHmm}",
                DefaultExt = ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                    if (extension == ".xlsx")
                    {
                        MainWindowHelper.ExportDataGridToExcel(dataGrid, saveFileDialog.FileName);
                    }
                    else
                    {
                        MainWindowHelper.ExportDataGridToCsv(dataGrid, saveFileDialog.FileName);
                    }

                   // MessageBox.Show("Експорт завершено успішно!");
                    CustomMessageBox.ShowCentered("Експорт завершено успішно!", "Успіх✔️");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при експорті: {ex.Message}");
                }
            }
        }

        private void Config_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ExitApp_Click(object sender, RoutedEventArgs e) => this.Close();

        //private void MenuArchive_Click(object sender, RoutedEventArgs e)
        //{
        //    var _windowArchiveFilter = App.Host.Services.GetRequiredService<WindowArchiveFilter>();
        //    var _archiveFilterVM = (ArchiveFilterVM)_windowArchiveFilter.DataContext;


        //    if (_archiveFilterVM != null)
        //    {
        //        // Создаем именованный обработчик, чтобы можно было отписаться
        //        Func<Task> handler2 = null;
        //        handler2 = async () =>
        //        {
        //            if (this.DataContext is MainViewModel mainVm)
        //            {
        //                await mainVm.LoadTemplatesAsync();
        //            }
        //        };

        //        _archiveFilterVM.ArchiveFilterVMChanged += handler2;
        //        _windowArchiveFilter.Owner = this;
        //        _windowArchiveFilter.ShowDialog();
        //        _archiveFilterVM.ArchiveFilterVMChanged -= handler2;
        //    }
        //}


        private void MenuArchive_Click(object sender, RoutedEventArgs e)
        {
            var _windowArchiveFilter = App.Host.Services.GetRequiredService<WindowArchiveFilter>();
            var _archiveFilterVM = (ArchiveFilterVM)_windowArchiveFilter.DataContext;

            if (_archiveFilterVM != null)
            {
                Func<Task> handler2 = null;
                handler2 = async () =>
                {
                    if (this.DataContext is MainViewModel mainVm)
                    {
                        // ПЕРЕДАЧА ДАННЫХ:
                        // Переключаемся в UI поток для безопасного обновления коллекции
                        await Dispatcher.InvokeAsync(() =>
                        {
                            mainVm.OrdersMS.Clear();
                            foreach (var item in _archiveFilterVM.OrdersMS)
                            {
                                mainVm.OrdersMS.Add(item);
                            }

                            // Обновляем локальный кэш для фильтрации в главном окне
                            mainVm._allLoadedFilterOrders = mainVm.OrdersMS.ToList();
                            mainVm._deletedOrders = new List<OrderModel>();
                        });
                    }
                };

                _archiveFilterVM.ArchiveFilterVMChanged += handler2;
                _windowArchiveFilter.Owner = this;
                _windowArchiveFilter.ShowDialog();

                // После закрытия окна отписываемся, чтобы избежать утечек памяти
                _archiveFilterVM.ArchiveFilterVMChanged -= handler2;
            }
        }

        private void ScrollToTop_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Items.Count > 0)
            {
                // Прокручиваем к первому элементу
                var firstItem = dataGrid.Items[0];
                dataGrid.ScrollIntoView(firstItem);
              //  dataGrid.SelectedItem = firstItem;
            }
        }

        private void ScrollToBottom_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.Items.Count > 0)
            {
                // Прокручиваем к последнему элементу
                var lastItem = dataGrid.Items[dataGrid.Items.Count - 1];
                dataGrid.ScrollIntoView(lastItem);
             //   dataGrid.SelectedItem = lastItem;
            }
        }
    }
}