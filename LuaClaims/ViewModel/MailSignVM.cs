using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;

namespace LuaClaims.ViewModel
{
    public class MailSignVM : INotifyPropertyChanged
    {

        private readonly IMailSignRepository _mailSignRepository;
        private Mailsign _selectedSign;
        private bool _isEditing;

        public Mailsign SelectedSign
        {
            get => _selectedSign;
            set
            {
                _selectedSign = value;
                IsEditing = value != null;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedSignImageSource));
            }
        }

        public bool IsEditing
        {
            get => _isEditing;
            set
            {
                _isEditing = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Mailsign> Signs { get; set; } = new ObservableCollection<Mailsign>();

        // Конвертер byte[] -> ImageSource для превью
        public ImageSource SelectedSignImageSource => MailHelperClass.BytesToImage(SelectedSign?.Image);
        public ICommand AddNewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SelectImageCommand { get; }
        public ICommand DeleteCommand { get; }


        // Событие, на которое подпишется MainWindow
        public event Func<Task> MilSignVMChanged;
        private async Task NotifyChanges()
        {
            if (MilSignVMChanged != null)
            {
                await MilSignVMChanged.Invoke();
            }
        }


        public MailSignVM(IMailSignRepository mailSignRepository)
        {
            _mailSignRepository = mailSignRepository;
          
            AddNewCommand = new RelayCommand(_ => { SelectedSign = new Mailsign { Name = "Новий підпис" }; });
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            SelectImageCommand = new RelayCommand(_ => SelectImage());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync());

            LoadData();
        }

        private async Task LoadData()
        {
            var list = await _mailSignRepository.GetAllAsync();
            Signs.Clear();
            foreach (var item in list) Signs.Add(item);
        }

        private void SelectImage()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
               // SelectedSign.Image = File.ReadAllBytes(dlg.FileName).Select(b => (byte?)b).ToArray();    // img------>>> bytes
                SelectedSign.Image = File.ReadAllBytes(dlg.FileName);
                OnPropertyChanged(nameof(SelectedSignImageSource));
            }
        }

        //сначала сохраняем, потом ждем полной загрузки обновленного списка, и только потом уведомляем систему.
        private async Task SaveAsync()
        {
            if (SelectedSign.ID == 0)
                await _mailSignRepository.AddAsync(SelectedSign);
            else
                _mailSignRepository.Update(SelectedSign);

            await _mailSignRepository.SaveAsync();

            // Теперь мы ЖДЕМ завершения загрузки
            await LoadData();

            await NotifyChanges();
        }

        private async Task DeleteAsync()
        {
            if (SelectedSign != null && SelectedSign.ID != 0)
            {
                _mailSignRepository.Delete(SelectedSign);
                await _mailSignRepository.SaveAsync();
                LoadData();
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
