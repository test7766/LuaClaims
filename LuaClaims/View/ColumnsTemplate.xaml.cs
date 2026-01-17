using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{

    public partial class ColumnsTemplate : IEntity
    {
        public int ID { get; set; } // Теперь это свойство соответствует интерфейсу
        private List<string> allHeaders;
        string dbPath = string.Empty;
        string tableName = string.Empty;
        string TemplatetableName = "TempTables";
    
        DataTable? ordersDT = new DataTable();



        // событие, которое вернёт список
        public event Action<List<string>> ColumnsSelected;



        private readonly ColumnsTemplateVM _viewModel;

        public ColumnsTemplate(ColumnsTemplateVM viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            this.DataContext = _viewModel; // Устанавливаем привязку данных
        }



        private void LoadDat_Window(object sender, RoutedEventArgs e)
        {
            var headerMapping = ColumnsFilterHelper.GetHeaderMapping(this.FindResource("mssqlGrig"));

            var vm = (ColumnsTemplateVM)this.DataContext;
            vm.AvailableHeaderMapping = headerMapping;

            // Заполняем левую колонку "Доступні поля" красивыми именами
            vm.LeftDisplayColumns.Clear();
            foreach (var name in headerMapping.Values)
            {
                vm.LeftDisplayColumns.Add(name);
            }
        }
       









        // ПРИМЕНЕНИЕ шаблона при выборе в ComboBox
        private void CmbTemplates_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTemplates.SelectedItem is ColumnTemplate selectedTemplate)
            {
                // Очищаем ListBox и заполняем его колонками из выбранного шаблона
                lsbrigthAddCols.Items.Clear();
                foreach (var column in selectedTemplate.Columns)
                {
                    lsbrigthAddCols.Items.Add(column);
                }
            }
        }



        private async void BtnAddNewTemplate_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем DataContext и вызываем метод из ViewModel
            if (DataContext is ColumnsTemplateVM vm)
            {
                // Делаем кнопку временно неактивной, чтобы избежать двойного клика
                var button = sender as Button;
                if (button != null) button.IsEnabled = false;
                try
                {
                    await vm.AddNewTemplateAsync();
                }
                finally
                {
                    if (button != null) button.IsEnabled = true;
                }
            }

        }

 

        private string PromptForInput(string prompt, string title = "Ввод")
        {

            var inputBox = new ColumnTemplateInputWindBox(prompt, title);
            if (inputBox.ShowDialog() == true)
                return inputBox.ResponseText;



            return null;

        }

        private async void BtnRenameTemplate_Click(object sender, RoutedEventArgs e)
        {

            if (DataContext is ColumnsTemplateVM vm)
                await vm.RenameTemplateAsync(vm.SelectedTemplate.ID);

        }

        private async void BtnDeleteTemplate_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is ColumnsTemplateVM vm)
                await vm.DeleteTemplateAsync();

        }



        private void btnCloseWindow_Click(object sender, RoutedEventArgs e) => this.Close();

        private void btnSaveColumn_Click(object sender, RoutedEventArgs e)
        {
            List<string> selectedColumns = lsbrigthAddCols.Items
            .OfType<string>() // или .Cast<string>() если точно строки
            .ToList();


            // вызов события и передача списка
            ColumnsSelected?.Invoke(selectedColumns);
        }



        // В обработчике кнопки "Додати"
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in lstAllColumns.SelectedItems)
            {
                string columnName = item.ToString();
                if (!_viewModel.AddedColumns.Contains(columnName))
                {
                    // Добавляем во ViewModel, а не в ListBox.Items напрямую!
                    _viewModel.AddedColumns.Add(columnName);
                }
            }

            // Принудительно просим WPF перепроверить CanExecute команд
            CommandManager.InvalidateRequerySuggested();
        }
  


        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            var selected = lsbrigthAddCols.SelectedItems.Cast<string>().ToList();
            foreach (var item in selected)
            {
                _viewModel.AddedColumns.Remove(item);
            }
            CommandManager.InvalidateRequerySuggested();
        }

        private void lstAllColumns_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstAllColumns.SelectedItem != null)
            {
                string? col = lstAllColumns.SelectedItem.ToString();
                if (!lsbrigthAddCols.Items.Contains(col))
                    _viewModel.AddedColumns.Add(col);
               // lsbrigthAddCols.Items.Add(col);
            }
        }

        //private void btnclearList_Click(object sender, RoutedEventArgs e)
        // => lsbrigthAddCols.Items.Clear();

        private void btnclearList_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddedColumns.Clear();
            CommandManager.InvalidateRequerySuggested();
        }

        private void lstRigthColumns_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lsbrigthAddCols.SelectedItem != null)
            {
                string? col = lsbrigthAddCols.SelectedItem.ToString();
                _viewModel.AddedColumns.Remove(col);
                //  lsbrigthAddCols.Items.Remove(col);
            }
        }

        private void btnAddAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in lstAllColumns.Items)
            {
                string columnName = item.ToString();
          
                    _viewModel.AddedColumns.Add(columnName);
               
            }

            // Принудительно просим WPF перепроверить CanExecute команд
            CommandManager.InvalidateRequerySuggested();
        }

        private void btnRemoveAll_Click(object sender, RoutedEventArgs e)
        {
            var selected = lsbrigthAddCols.Items.Cast<string>().ToList();
            foreach (var item in selected)
            {
                _viewModel.AddedColumns.Remove(item);
            }
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
