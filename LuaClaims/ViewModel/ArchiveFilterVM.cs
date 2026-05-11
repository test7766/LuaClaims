using LuaClaims.ClassHelper;
using LuaClaims.Data;
using LuaClaims.Data.Repo;
using LuaClaims.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{
    public class ArchiveFilterVM : INotifyPropertyChanged
    {
        // В ArchiveFilterVM
        // Добавляем Action, который будет принимать список полученных моделей
        public event Action<ObservableCollection<OrderModel>> OnDataLoaded;
        public ObservableCollection<OrderModel> OrdersMS { get; set; } = new ObservableCollection<OrderModel>();






        private string _rowCount;
        public string RowCount
        {
            get => _rowCount;
            set { _rowCount = value; OnPropertyChanged(); }
        }

        private DateTime? _startDate;
        public DateTime? StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }


        private DateTime? _endDate;
        public DateTime? EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }







        // Событие, на которое подпишется MainWindow
        public event Func<Task> ArchiveFilterVMChanged;
        private async Task NotifyChanges()
        {
            if (ArchiveFilterVMChanged != null)
            {
                await ArchiveFilterVMChanged.Invoke();
            }
        }


        public ICommand ApplyFilterCommand { get; }

        private readonly IOrderRepository _orderRepository;

        public ArchiveFilterVM(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
            RowCount = "Всі";

            ApplyFilterCommand = new RelayCommand(_ => ExecuteApplyFilterCommand(), _ => CanApplyFilterCommand());
        }



        private bool CanApplyFilterCommand()
        {

           return ((_startDate != null && _endDate != null) && (_startDate <= _endDate)) ? true : false;
        }

        private async void ExecuteApplyFilterCommand()
        {


            // Вызываем загрузку (теперь она должна возвращать данные или мы передадим коллекцию)
            await MssqlClass.LoadDataArchiveAsync(this, _orderRepository);

            // 2. Уведомляем MainWindow о том, что данные готовы
            await NotifyChanges();




        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
