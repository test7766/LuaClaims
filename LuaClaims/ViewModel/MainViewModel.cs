using LuaClaims.ClassHelper;
using LuaClaims.Data;
using LuaClaims.Data.Repo;
using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{

    public class MainViewModel : INotifyPropertyChanged
    {
        private OrderState _state = OrderState.Unchanged;
        public OrderState State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(); }
        }

        private readonly IOrderRepository _orderRepository;
        private readonly IColumnTemplateRepository _columnTemplateRepository;

        // Коллекция, к которой будет привязан DataGrid в UI
        public ObservableCollection<OrderModel> OrdersMS { get; set; } = new ObservableCollection<OrderModel>();
        public ObservableCollection<OrderModel> OrdersBQ { get; set; } = new ObservableCollection<OrderModel>();

        //Список смертников 
        public List<OrderModel> _deletedOrders = new List<OrderModel>();


        // Команда для кнопки "Завантажити"
        public ICommand LoadDataCommand { get; }
        public ICommand FindBQCommand { get; } //для bq полей
        public ICommand SaveToSqlCommand { get; }
        public ICommand ExportExcelCommand { get; }

        public ICommand SaveBqtoMSsqlCommand { get; }

        //оислеживания состояния
        public ICommand AddOrderCommand { get; }
        public ICommand DeleteOrderCommand { get; }

        #region Propertys

        //<---> bigQuery Grid
        private DataTable _currentDataBQ;
        public DataTable CurrentDataBQ
        {
            get => _currentDataBQ;
            set
            {
                _currentDataBQ = value;
                OnPropertyChanged();
            }
        }

        //<---> Mssql Grid
        private DataTable _currentDataMS;
        public DataTable CurrentDataMS
        {
            get => _currentDataMS;
            set
            {
                _currentDataMS = value;
                OnPropertyChanged();
            }
        }



        private string _orderNumber;
        public string OrderNumber
        {
            get => _orderNumber;
            set { _orderNumber = value; OnPropertyChanged(); }
        }
        private string _articleNumber;
        public string ArticleNumber
        {
            get => _articleNumber;
            set { _articleNumber = value; OnPropertyChanged(); }
        }



        // состояния во ViewModel  "защита от дурака"  блокировка кнопки во время поиска
        private bool _isSearching;
        public bool IsSearching
        {
            get => _isSearching;
            set
            {
                _isSearching = value;
                OnPropertyChanged(); // Уведомляем UI об изменении
                                     // принудительно просим команды перепроверить CanExecute
                CommandManager.InvalidateRequerySuggested();
            }
        }
        #endregion


        #region ColumnTamplates


        // Коллекция всех шаблонов из БД для MainWindow
        public ObservableCollection<ColumnTemplate> Templates { get; set; } = new ObservableCollection<ColumnTemplate>();
        // Выбранный шаблон 
        private ColumnTemplate _selectedTemplate;
        public ColumnTemplate SelectedTemplate
        {
            get => _selectedTemplate;
            set
            {
                _selectedTemplate = value;
                OnPropertyChanged();
                if (value != null)
                {
                    ApplyTemplate(value);// Применяем фильтр колонок
                }

            }
        }
        // Событие для уведомления View о необходимости скрыть/показать колонки
        public event Action<List<string>> RequestApplyTemplate;


        #endregion
        //////////////////////////////////////////Живой поиск//////////////Start///////////////////////////

        // Представление для фильтрации
        public ICollectionView OrdersView { get; set; }
        // Список имен свойств, которые сейчас видимы (для поиска)
        public List<string> CurrentVisibleColumns { get; set; } = new List<string>();
        /////////////////////////////////////////Живой поиск//////////////Stop///////////////////////////


        ///////////////////////////////////ФИЛЬТРИ/////////////////////START//////////////////////////////////
        public List<OrderModel> _allLoadedFilterOrders = new List<OrderModel>();




        public MainViewModel(IOrderRepository orderRepository, IColumnTemplateRepository columnTemplateRepository)
        {
            _orderRepository = orderRepository;
            _columnTemplateRepository = columnTemplateRepository;

            _currentDataBQ = Mapers.CreateEmptyTableFromResources();

            // For BQ
            FindBQCommand = new RelayCommand(ExecuteParamBqFind, CanExecuteParamBqFind);

            // For Mssql
            LoadDataCommand = new RelayCommand(async _ => await MssqlClass.LoadDataAsync(this, _orderRepository));

            // Команда добавления не требует параметров
            AddOrderCommand = new RelayCommand(_ => ExecuteAddOrder());

            // Команда удаления ожидает объект OrderModel (из SelectedItem в DataGrid)
            DeleteOrderCommand = new RelayCommand(obj => ExecuteDeleteOrder(obj as OrderModel), obj => obj is OrderModel);


            SaveToSqlCommand = new RelayCommand(async _ => await MssqlClass.SaveToSqlAsync(_orderRepository, OrdersMS, _deletedOrders), _ => CanSave());


      //      ExportExcelCommand = new RelayCommand(ExecuteExportToExcel, _ => CanExportToExcel());

            // Команда сохранения полученных данных c BQ в MSSQL
            SaveBqtoMSsqlCommand = new RelayCommand(async _ => await ExecuteSaveBqToSql(), _ => CanSaveBqData());

            _ = LoadTemplatesAsync();

            // Создаем View для привязки к DataGrid (живой поиск)
            OrdersView = CollectionViewSource.GetDefaultView(OrdersMS); //<------ WARNING!!!!!
        }


        //public  void ExecuteExportToExcel(object param)
        //{

        //}
        //private bool CanExportToExcel()
        //{
        //    var anyDataGrid = OrdersMS.Any();
        //    return anyDataGrid;
        //}





        public async Task LoadTemplatesAsync()
        {
            var data = await _columnTemplateRepository.GetAllAsync();
            Templates.Clear();
            foreach (var item in data) Templates.Add(item);
        }





        private void ApplyTemplate(ColumnTemplate template)
        {
            if (template != null)
            {
                RequestApplyTemplate?.Invoke(template.Columns);
            }
        }



        // Метод для обновления фильтра(живой поиск)
        public void FilterData(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                OrdersView.Filter = null;
                return;
            }

            OrdersView.Filter = (obj) =>
            {
                if (obj is OrderModel item)
                {
                    // Поиск только по тем колонкам, которые сейчас видимы
                    foreach (var propName in CurrentVisibleColumns)
                    {
                        var propValue = item.GetType().GetProperty(propName)?.GetValue(item, null);
                        if (propValue != null && propValue.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase))
                        {
                            return true; // Нашли совпадение — оставляем строку
                        }
                    }
                }
                return false;
            };
        }











        public void ExecuteDeleteOrder(OrderModel order)
        {
            if (order == null) return;

            // Если объект уже был в базе (не только что созданный), 
            // добавляем его в список на удаление из БД
            if (order.State != OrderState.Added)
            {
                order.State = OrderState.Deleted;
                _deletedOrders.Add(order);
            }

            OrdersMS.Remove(order);
        }



        private void ExecuteAddOrder()//добавлене с кнопки
        {
            var newOrder = new OrderModel { State = OrderState.Added };
            OrdersMS.Add(newOrder);
        }



        private bool CanSave()
        {
            //// Проверяем на null саму таблицу
            //if (CurrentDataMS == null) return false;

            //// Ищем любые изменения (Added, Modified или Deleted)
            //// Метод GetChanges вернет null, если изменений нет
            //var changes = CurrentDataMS.GetChanges(DataRowState.Added | DataRowState.Modified | DataRowState.Deleted);

            //return changes != null;
            // 1. Проверяем, есть ли новые или измененные записи в основной коллекции
            bool hasChangesInOrders = OrdersMS.Any(o => o.State == OrderState.Added || o.State == OrderState.Modified);

            // 2. Проверяем, есть ли записи в списке на удаление
            bool hasDeletedOrders = _deletedOrders.Any();



            return hasChangesInOrders || hasDeletedOrders;
        }




        ////---------------------------BIGQUERY---------PARAMETERS---------ORDER--ARTICLE---------------------------/////////////////////////////////////////////////////

        #region BIGQUERY_Params
        private bool CanExecuteParamBqFind(object parameter)
        {
            if (IsSearching) return false;

            // 1. Проверка на null или пустые строки (базовая защита)
            if (string.IsNullOrWhiteSpace(OrderNumber) || string.IsNullOrWhiteSpace(ArticleNumber))
                return false;

            // 2. Разбиваем текст на массивы строк
            // Используем RemoveEmptyEntries, чтобы пустые переводы строк не считались как элементы
            var orders = OrderNumber.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
            var articles = ArticleNumber.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

            // 3. Условие активации:
            // - В обоих полях есть хотя бы по одной строке
            // - Количество строк в поле "Замовлення" строго равно количеству в поле "Артикул"
            return orders.Length > 0 && orders.Length == articles.Length;
        }






        private async void ExecuteParamBqFind(object parameter)
        {
            // 1. Блокируем кнопку
            IsSearching = true;

            try
            {
                OrdersBQ.Clear();

                // 1. Подготавливаем входные данные
                // Если у вас поиск идет по одиночным полям из UI:
                string searchOrder = OrderNumber?.Trim() ?? string.Empty;
                string searchArticle = ArticleNumber?.Trim() ?? string.Empty;

                string processedOrder = MainWindowHelper.OrderArticleProcessing(searchOrder, true);
                string processedArticle = MainWindowHelper.OrderArticleProcessing(searchArticle, false);

                // 2. Загружаем то, что есть в BigQuery
                var bqResults = await BigqueryClass.LoadFromBQ(searchOrder, searchArticle);

                OrdersBQ.Clear();
                foreach (var order in bqResults)
                {
                    OrdersBQ.Add(order);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка під час пошуку: {ex.Message}");
            }
            finally
            {
                // 3. Разблокируем кнопку в любом случае по окончании
                IsSearching = false;
            }

        }



        #endregion



        //----------------------------SAVE BQ to MSSQL--------------------------------------------------------------------------------------
        // Проверка: можно ли сохранить (есть ли данные в таблице BQ)
        private bool CanSaveBqData()
        {
            //  return CurrentDataBQ != null && CurrentDataBQ.Rows.Count > 0;
           
            return OrdersBQ.Count() > 0;
           

        }

        private async Task ExecuteSaveBqToSql()
        {
            // Проверяем, есть ли данные в нашей основной коллекции Orders
            //    if (Orders == null || !Orders.Any()) return;
            if (!OrdersBQ.Any()) return;

            try
            {
                // 1. Конвертируем OrderModel из UI в сущности Order для базы данных
                // Мы используем ваш обновленный метод ToEntity
                var entitiesToAdd = OrdersBQ.Select(model => Mapers.OrderModelToOrder(model)).ToList();

                // 2. Добавляем весь диапазон в контекст EF
                // Это пометит все новые записи как EntityState.Added
                await _orderRepository.AddRangeAsync(entitiesToAdd);

                // 3. Сохраняем изменения в MSSQL одним пакетом
                await _orderRepository.SaveAsync();

              //  MessageBox.Show("Дані успішно перенесені из BigQuery в MSSQL!", "Успіх");
                CustomMessageBox.ShowCentered($"Збережено {OrdersBQ.Count()}  записів в журнал!", "Успіх");

                // 4. Сбрасываем статус моделей на Unchanged, так как они теперь есть в базе
                foreach (var order in OrdersMS)
                {
                    order.State = OrderState.Unchanged;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні: {ex.Message}");
            }
        }





        ////////////////Фильтри////////////////
        // Метод для обновления количества строк
        public void UpdateRowsCount()
        {
            // 1. Проверяем наличие закэшированных данных в мастер-списке
            if (_allLoadedFilterOrders == null || !_allLoadedFilterOrders.Any()) return;

            // 2. Берем данные из мастер-списка (там всегда полная копия из БД)
            // Добавляем .ToList(), чтобы сразу зафиксировать результат в памяти
            var limitedData = _allLoadedFilterOrders.ToList();

            // 3. Теперь можно безопасно очищать UI-коллекцию
            OrdersMS.Clear();

            // 4. Заполняем её выбранным количеством строк
            foreach (var item in limitedData)
            {
                OrdersMS.Add(item);
            }

            // 5. Обновляем View для применения живого поиска к новым строкам
            OrdersView?.Refresh();
        }



        public void ApplyComplexFilter(
            int? rowCount,
            DateTime? start,
            DateTime? end,
            bool isShipmentDate,
            List<string> selectedTypes) // Новый параметр
        {
            if (_allLoadedFilterOrders == null || !_allLoadedFilterOrders.Any()) return;

            // 1. Начинаем с полного кэша данных
            IEnumerable<OrderModel> filtered = _allLoadedFilterOrders;

            // 2. Фильтр по датам
            if (start.HasValue && end.HasValue)
            {
                filtered = filtered.Where(x =>
                {
                    DateTime? dateToCompare = isShipmentDate ? x.ShippingDate : x.ClaimReceivedDate;
                    return dateToCompare >= start.Value && dateToCompare <= end.Value;
                });
            }

            // 3. Фильтр по типам рекламации (CheckBox) с поддержкой частичного совпадения
            if (selectedTypes != null && selectedTypes.Count > 0)
            {
                filtered = filtered.Where(x =>
                {
                    // Приводим значение из БД к нижнему регистру для сравнения
                    string dbType = string.IsNullOrEmpty(x.ClaimType) ? "порожні" : x.ClaimType.ToLower().Trim();

                    // Проверяем: начинается ли значение из БД на любой из выбранных фильтров
                    // (Напр. если в списке есть "брак", то "брак_лаб" вернет true)
                    return selectedTypes.Any(selected => dbType.StartsWith(selected));
                });
            }

            // 4. Ограничение количества (Take всегда последний)
            if (rowCount.HasValue && rowCount.Value > 0)
            {

                filtered = filtered.OrderByDescending(x => x.UpdateRecordDate);
                filtered = filtered.Take(rowCount.Value);
            }

            // 5. Обновляем UI коллекцию
            var result = filtered.OrderBy(x => x.ID).ToList();
           

            OrdersMS.Clear();

            foreach (var item in result)
            {
                OrdersMS.Add(item);
            }

            OrdersView?.Refresh();
        }





   




        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
