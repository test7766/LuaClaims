using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using LuaClaims.ViewModel;
using System.Collections.ObjectModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace LuaClaims.Data
{
    public class MssqlClass
    {


        public MssqlClass()
        {
         
        }

        //load from Mssql
        public static async Task LoadDataAsync(MainViewModel viewModel, IOrderRepository _orderRepository)
        {
            var waitingWindow = new WaitingWindow();
            waitingWindow.Show();
            try
            {
            
                // 1. Получение данных из БД через репозиторий
                //   IEnumerable<Order> ordersFromDb = await _orderRepository.GetAllAsync();
                IEnumerable<Order> ordersFromDb = await _orderRepository.GetAllLastDaysAsync(45);

                // 2. Маппинг в список моделей мапиг с IEnumerable<Order> ----> ObservableCollection<OrderModel>
                ObservableCollection<OrderModel> mappedDatObColl = Mapers.MapEntityToObsrv(ordersFromDb);

                // 3. Обновление ObservableCollection (Orders) ObservableCollection<OrderModel> ---> ObservableCollection<OrderModel>
                viewModel.OrdersMS.Clear();
                foreach (var item in mappedDatObColl)
                {
                    viewModel.OrdersMS.Add(item);
                }

                // 4. Обновление DataTable (CurrentDataMS)
                // Используем созданный ранее метод ToDataTable

                viewModel._allLoadedFilterOrders = viewModel.OrdersMS.ToList();
                //viewModel.CurrentDataMS = Mapers.ToDataTable(mappedDatObColl); //ObservableCollection<OrderModel> --> DataTable
                //viewModel.CurrentDataMS.AcceptChanges();

                viewModel._deletedOrders = new List<OrderModel>();

                //  MessageBox.Show($"Знайдено: {ordersFromDb.Count()} записів", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                //   MessageBox.Show(App.Current.MainWindow, $"Знайдено: {ordersFromDb.Count()} записів", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                CustomMessageBox.ShowCentered($"Знайдено: {ordersFromDb.Count()} записів", "Успіх");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}");
            }
            finally { 
                waitingWindow.Close();
            }
        }



        public static async Task LoadDataArchiveAsync(ArchiveFilterVM archiveFilterVM, IOrderRepository _orderRepository)
        {
            int rowcount = 0;
            try
            {
                if (archiveFilterVM.RowCount != "Всі")
                    rowcount = Convert.ToInt32(archiveFilterVM.RowCount);
                
             

                IEnumerable<Order> ordersFromDb = await _orderRepository.GetArchive(archiveFilterVM.StartDate, archiveFilterVM.EndDate, rowcount);
              //  IEnumerable<Order> ordersFromDb = await _orderRepository.GetAllLastDaysAsync(45);


                ObservableCollection<OrderModel> mappedDataFromArchive = Mapers.MapEntityToObsrv(ordersFromDb);


                archiveFilterVM.OrdersMS.Clear();
                foreach (var item in mappedDataFromArchive)
                {
                    archiveFilterVM.OrdersMS.Add(item);
                }

              
               // MessageBox.Show(App.Current.MainWindow,$"Знайдено: {ordersFromDb.Count()} записів", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                CustomMessageBox.ShowCentered( $"Знайдено: {ordersFromDb.Count()} записів","Успіх");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}");
            }


        }




        //кнопка зберeгти  (додати оновити видалити) для DataTable
        public static async Task SaveToSqlAsync( IOrderRepository _orderRepository, ObservableCollection<OrderModel> OrdersMS, List<OrderModel> _deletedOrders)
        {

     
            var waitingWindow = new WaitingWindow();
            waitingWindow.Show();


            try
            {
                // 1. Массовое удаление
                if (_deletedOrders.Any())
                {
                    // Здесь нужно преобразовать OrderModel в сущность Order для EF
                    var entitiesToDelete = _deletedOrders.Select(m => Mapers.OrderModelToOrder(m));
                    _orderRepository.DeleteRange(entitiesToDelete);
                    _deletedOrders.Clear();
                }


                // 2. Массовое обновление
                var modified = OrdersMS.Where(o => o.State == OrderState.Modified).ToList();
      

                if (modified.Any())
                {
                    var entitiesToUpdate = modified.Select(m => Mapers.OrderModelToOrder(m));
                    _orderRepository.UpdateRange(entitiesToUpdate);
                }


                // 3. Добавление новых
                var added = OrdersMS.Where(o => o.State == OrderState.Added).ToList();
                if (added.Any())
                {
                    // Если вы используете BulkInsert для скорости (SqlBulkCopy), 
                    // оставьте старый метод. Если записей немного, можно через EF:
                    foreach (var model in added)
                    {
                        await _orderRepository.AddAsync(Mapers.OrderModelToOrder(model));
                    }
                }




                // 3. Сохраняем всё одним махом через EF
                await _orderRepository.SaveAsync();

                // 4. Фиксируем изменения в DataTable, чтобы RowState снова стали Unchanged
             //   CurrentDataMS.AcceptChanges();

                // Сброс состояний в UI
                foreach (var o in OrdersMS) o.State = OrderState.Unchanged;


              //  MessageBox.Show("Дані успішно синхронізовані з MSSQL!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                CustomMessageBox.ShowCentered($"Дані успішно синхронізовані з журналом!", "Успіх");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                waitingWindow.Close();
            }
        }



        public static async Task<bool> SaveTemplateToSqlAsync(
            IColumnTemplateRepository columnTemplateRepository,
            List<string> latinColumns,
            ColumnTemplate templateToUpdate)
        {
            try
            {
                // Обновляем данные в существующем объекте
                templateToUpdate.Columns = latinColumns;

                columnTemplateRepository.Update(templateToUpdate);
                await columnTemplateRepository.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}");
                return false;
            }
        }












    }
}
