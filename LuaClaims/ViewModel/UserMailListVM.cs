using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{


    public class UserMailListVM : INotifyPropertyChanged
    {
   

        private readonly IUserMailListRepository _userMailListRepository;
        private UserMailList _selectedItem;

        public event Func<Task> UserMailListVMChanged;

        public ObservableCollection<UserMailList> MailLists { get; set; } = new ObservableCollection<UserMailList>();

        public UserMailList SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        private readonly SemaphoreSlim _databaseSemaphore = new SemaphoreSlim(1, 1);
        public UserMailListVM(IUserMailListRepository userMailListRepository)
        {
            _userMailListRepository = userMailListRepository;

            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());
            AddCommand = new RelayCommand(_ => { SelectedItem = new UserMailList { Name = "Нова група" }; });

            _ = LoadDataAsync();

        }


        private async Task LoadDataAsync()
        {
            // 1. Ждем доступа к базе данных
            await _databaseSemaphore.WaitAsync();

            try
            {
                // 2. Получаем данные в фоновом потоке
                var data = await _userMailListRepository.GetAllAsync();

                // 3. Используем InvokeAsync для обновления UI без блокировки текущего потока
                await App.Current.Dispatcher.InvokeAsync(() =>
                {
                    MailLists.Clear();
                    foreach (var item in data)
                    {
                        MailLists.Add(item);
                    }
                });
            }
            catch (Exception ex)
            {
                // Рекомендуется добавить логирование ошибок, чтобы не гадать, почему список пуст
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
            finally
            {
                // 4. ОБЯЗАТЕЛЬНО освобождаем семафор
                _databaseSemaphore.Release();
            }
        }

        private async Task SaveAsync()
        {
            if (SelectedItem == null) return;
            if (SelectedItem.ID == 0) await _userMailListRepository.AddAsync(SelectedItem);
            else _userMailListRepository.Update(SelectedItem);

            await _userMailListRepository.SaveAsync();
            await LoadDataAsync();
            UserMailListVMChanged?.Invoke();
        }

        private async Task DeleteAsync()
        {
            if (SelectedItem != null && SelectedItem.ID != 0)
            {
                _userMailListRepository.Delete(SelectedItem);
                await _userMailListRepository.SaveAsync();
                await LoadDataAsync();
                UserMailListVMChanged?.Invoke();
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
