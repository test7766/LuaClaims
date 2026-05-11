using LuaClaims.ClassHelper;
using LuaClaims.Data;
using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{
    // 1. УБИРАЕМ наследование от ColumnsTemplate!
    public class ColumnsTemplateVM : INotifyPropertyChanged
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IColumnTemplateRepository _columnTemplateRepository;

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }


        // Коллекция, которая будет синхронизирована с правым ListBox
        public ObservableCollection<string> AddedColumns { get; set; } = new ObservableCollection<string>();

        public ICommand SaveTampleteToSqlCommand { get; }





        // Словарь: Ключ = PropertyName (Id), Значение = Header (Номер)
        public Dictionary<string, string> AvailableHeaderMapping { get; set; } = new Dictionary<string, string>();

        // Список для отображения в левой части (только красивые названия)
        public ObservableCollection<string> LeftDisplayColumns { get; set; } = new ObservableCollection<string>();

        // Список для правой части (только красивые названия)
        public ObservableCollection<string> RightDisplayColumns { get; set; } = new ObservableCollection<string>();

        // Список всех шаблонов для ComboBox
        public ObservableCollection<ColumnTemplate> AllTemplates { get; set; } = new ObservableCollection<ColumnTemplate>();

        // Выбранный шаблон в ComboBox
        private ColumnTemplate _selectedTemplate;
        public ColumnTemplate SelectedTemplate
        {
            get => _selectedTemplate;
            set
            {
                _selectedTemplate = value;
                OnPropertyChanged();
                // Когда пользователь выбирает шаблон, заполняем правую колонку
                OnTemplateSelected();
            }
        }


        // Событие, на которое подпишется MainWindow
        public event Func<Task> TemplateChanged;

        private async Task NotifyChanges()
        {
            if (TemplateChanged != null)
            {
                await TemplateChanged.Invoke();
            }
        }





        public ColumnsTemplateVM(IOrderRepository orderRepository, IColumnTemplateRepository columnTemplateRepository)
        {
            _orderRepository = orderRepository;
            _columnTemplateRepository = columnTemplateRepository;

            //// Теперь команда проверяет состояние коллекции
            //SaveTampleteToSqlCommand = new RelayCommand(
            //    async _ => await MssqlClass.SaveTemplateToSqlAsync(_columnTemplateRepository, AddedColumns),
            //    _ => CanSaveTamplate()
            //);


            // Изменяем вызов на локальный метод ExecuteSaveTemplate
            SaveTampleteToSqlCommand = new RelayCommand(
                async _ => await ExecuteSaveTemplate(),
                _ => CanSaveTamplate() 
            );

            // Чтобы кнопка мгновенно реагировала на добавление/удаление элементов
            AddedColumns.CollectionChanged += (s, e) => CommandManager.InvalidateRequerySuggested();

            _ = LoadAllTemplatesAsync();
        }

        private bool CanSaveTamplate()
        {
            // Кнопка активна только если выбран шаблон И в нем есть колонки
            return !IsBusy && SelectedTemplate != null && AddedColumns.Count > 0;// Блокируем, если занято
        }




        private async Task ExecuteSaveTemplate()
        {
            try
            {

                if (IsBusy) return;

                // 1. Конвертируем кириллицу из AddedColumns обратно в латиницу для БД
                // Конвертируем кириллицу обратно в латиницу
                var latinNames = AddedColumns
                    .Select(displayName => AvailableHeaderMapping.FirstOrDefault(x => x.Value == displayName).Key ?? displayName)
                    .ToList();


                IsBusy = true;
                bool success = await MssqlClass.SaveTemplateToSqlAsync(_columnTemplateRepository, latinNames, SelectedTemplate);
                int id = SelectedTemplate.ID;
                if (success)
                {
                    //MessageBox.Show(
                    //$"Шаблон {SelectedTemplate.Name} збережено",
                    //"Підтвердження видалення",
                    //MessageBoxButton.OK,
                    //MessageBoxImage.Question);

                    CustomMessageBox.ShowCentered($"Шаблон {SelectedTemplate.Name} збережено", "Підтвердження збереження");

                    await LoadAllTemplatesAsync(); // Обновляем список в ComboBox

                    SelectedTemplate = AllTemplates.FirstOrDefault(t => t.ID == id);

                    await NotifyChanges(); // Уведомляем главное меню

                }
            }
            finally { IsBusy = false; }
        }


        public async Task LoadAllTemplatesAsync()
        {
            try
            {
                var templates = await _columnTemplateRepository.GetAllAsync();
                AllTemplates.Clear();
                foreach (var t in templates)
                {
                    AllTemplates.Add(t);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження шаблонів: {ex.Message}");
            }
        }



   




        private void OnTemplateSelected()
        {
            if (SelectedTemplate == null) return;

            AddedColumns.Clear();
            // В базе лежит латиница (Columns), превращаем её в кириллицу для отображения
            foreach (var latinName in SelectedTemplate.Columns)
            {
                if (AvailableHeaderMapping.TryGetValue(latinName, out var friendlyName))
                {
                    AddedColumns.Add(friendlyName);
                }
                else
                {
                    AddedColumns.Add(latinName); // Если маппинг не найден
                }
            }
            CommandManager.InvalidateRequerySuggested();
        }






        // Кнопка "+"
        public async Task AddNewTemplateAsync()
        {
            var dialog = new ColumnTemplateInputWindBox("Введіть назву нового шаблону:");
            dialog.Owner = App.Current.Windows.OfType<ColumnsTemplate>().FirstOrDefault();

            if (dialog.ShowDialog() == true)
            {
                string name = dialog.ResponseText;

                // Проверка на уникальность (опционально)
                if (AllTemplates.Any(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                   // MessageBox.Show("Шаблон з такою назвою вже існує!");
                    CustomMessageBox.ShowCentered($"Шаблон з такою назвою вже існує!", "УВАГА⚠️");
                    return;
                }

                var newTemplate = new ColumnTemplate { Name = name, ColumnsData = "[]" };
                await _columnTemplateRepository.AddAsync(newTemplate);
                await _columnTemplateRepository.SaveAsync();

                await LoadAllTemplatesAsync(); // Обновляем список
                SelectedTemplate = AllTemplates.FirstOrDefault(t => t.Name == name);
                await NotifyChanges(); // Уведомляем главное меню
            }
        }

        // Кнопка "Карандаш" (Переименование)
        public async Task RenameTemplateAsync(int? _id)
        {
            if (SelectedTemplate == null) return;

            var dialog = new ColumnTemplateInputWindBox("Введіть нову назву шаблону:", SelectedTemplate.Name);
            dialog.Owner = App.Current.Windows.OfType<ColumnsTemplate>().FirstOrDefault();

            if (dialog.ShowDialog() == true)
            {
                string newName = dialog.ResponseText;

                SelectedTemplate.Name = newName;

                 _columnTemplateRepository.Update(SelectedTemplate);

                // Предполагаем, что ваш репозиторий отслеживает изменения или имеет Update
                await _columnTemplateRepository.SaveAsync();

                await LoadAllTemplatesAsync();
                SelectedTemplate = AllTemplates.First(t => t.ID == _id);
                await NotifyChanges(); // Уведомляем главное меню
            }
        }

        // Кнопка "Корзина" (Удаление)
        //public async Task DeleteTemplateAsync()
        //{
        //    if (SelectedTemplate == null) return;

        //    var result = MessageBox.Show($"Ви впевнені, що хочете видалити шаблон '{SelectedTemplate.Name}'?",
        //        "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);

        //    if (result == MessageBoxResult.Yes)
        //    {
        //        _columnTemplateRepository.Delete(SelectedTemplate);
        //        await _columnTemplateRepository.SaveAsync();

        //        await LoadAllTemplatesAsync();
        //        AddedColumns.Clear();
        //        SelectedTemplate = null;
        //        await NotifyChanges(); // Уведомляем главное меню
        //    }
        //}

        public async Task DeleteTemplateAsync()
        {
            if (SelectedTemplate == null) return;

            // Вызываем ваше новое окно
            bool result = CustomMessageBoxYesNo.Show(
                $"Ви впевнені, що хочете видалити шаблон '{SelectedTemplate.Name}'?",
                "Підтвердження видалення",
                isWarning: true // Включит красный стиль и иконку удаления
            );

            if (result) // Если нажали "Так, видалити" (true)
            {
                _columnTemplateRepository.Delete(SelectedTemplate);
                await _columnTemplateRepository.SaveAsync();

                await LoadAllTemplatesAsync();
                AddedColumns.Clear();
                SelectedTemplate = null;
                await NotifyChanges();
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}