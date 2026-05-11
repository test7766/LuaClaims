using LuaClaims.ClassHelper;
using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace LuaClaims.ViewModel
{
    public class SendingMailVM : INotifyPropertyChanged
    {

        private static readonly string executableLocation = AppDomain.CurrentDomain.BaseDirectory;
        private static readonly string JsonKeyPath = Path.Combine(executableLocation, @"Key\credentialsGmail.json");




        private readonly IMailSignRepository _mailSignRepository;

        private ObservableCollection<Mailsign> _allSigns = new ObservableCollection<Mailsign>();
        public ObservableCollection<Mailsign> AllSigns
        {
            get => _allSigns;
            set { _allSigns = value; OnPropertyChanged(); }
        }


        private string _mailMessageText = "";
        public string MailMessageText
        {
            get => _mailMessageText;
            set
            {
                if (_mailMessageText == value) return; // Защита 1: не обновлять, если данные те же
                _mailMessageText = value;
                OnPropertyChanged();

                // Вместо вызова сеттера MailBody, просто обновляем его поле и уведомляем
                UpdateFullBodyInternal();
            }
        }
        private Mailsign _selectedSign;
        public Mailsign SelectedSign
        {
            get => _selectedSign;
            set
            {
                _selectedSign = value;
                OnPropertyChanged();
                UpdateFullBodyInternal();
            }
        }

        //body
        private string _mailBody;
        public string MailBody
        {
            get => _mailBody;
            set { _mailBody = value; OnPropertyChanged(); }
        }


        public ICommand SendReportCommand { get; }

        // Событие, на которое подпишется MainWindow
        public event Func<Task> SendingMailVMTemChanged;
        private async Task NotifyChanges()
        {
            if (SendingMailVMTemChanged != null)
            {
                await SendingMailVMTemChanged.Invoke();
            }
        }


        private string _mailTo;
        public string MailTo { get => _mailTo; set { _mailTo = value; OnPropertyChanged(); } }

        private string _mailCC;
        public string MailCC { get => _mailCC; set { _mailCC = value; OnPropertyChanged(); } }

        private string _mailSubject;
        public string MailSubject { get => _mailSubject; set { _mailSubject = value; OnPropertyChanged(); } }



        private ObservableCollection<string> _attachedFiles = new ObservableCollection<string>();
        public ObservableCollection<string> AttachedFiles
        {
            get => _attachedFiles;
            set { _attachedFiles = value; OnPropertyChanged(); }
        }




        //List Users mail
        private readonly IUserMailListRepository _userMailListRepository;
        public ObservableCollection<UserMailList> ContactLists { get; set; } = new ObservableCollection<UserMailList>();



        private readonly SemaphoreSlim _databaseSemaphore = new SemaphoreSlim(1, 1);
        public SendingMailVM(IMailSignRepository mailSignRepository, IUserMailListRepository userMailListRepository)
        {
            _mailSignRepository = mailSignRepository;
            _userMailListRepository = userMailListRepository;

            SendReportCommand = new RelayCommand(ExecuteSendReportTemplate, CanSendReportTamplate);


            _ = InitializeDataAsync();

        }

        private async Task InitializeDataAsync()
        {
            // Используем семафор, чтобы гарантировать эксклюзивный доступ к контексту базы
            await _databaseSemaphore.WaitAsync();
            try
            {
                // 1. Загружаем данные из репозиториев (фоновые потоки)
                var signs = await _mailSignRepository.GetAllAsync();
                var contacts = await _userMailListRepository.GetAllAsync();

                // 2. Одной операцией обновляем UI-коллекции
                await App.Current.Dispatcher.InvokeAsync(() =>
                {
                    AllSigns.Clear();
                    foreach (var s in signs) AllSigns.Add(s);

                    ContactLists.Clear();
                    foreach (var c in contacts) ContactLists.Add(c);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка инициализации: {ex.Message}");
            }
            finally
            {
                _databaseSemaphore.Release();
            }
        }





        //private void ApplySignature()
        //{
        //    if (SelectedSign != null)
        //    {
        //        string imageTag = "";

        //        // Если есть картинка, конвертируем её в Base64 для HTML
        //        if (SelectedSign.Image != null && SelectedSign.Image.Length > 0)
        //        {
        //            byte[] rawBytes = SelectedSign.Image.Select(b => b ?? 0).ToArray();
        //            string base64 = Convert.ToBase64String(rawBytes);
        //            imageTag = $"<br/><img src=\"data:image/png;base64,{base64}\" alt=\"signature\" />";
        //        }

        //        // Формируем HTML подпись (если MailBody — это HTML)
        //        string signatureHtml = $"<br/><br/>--<br/>{SelectedSign.Textsignature?.Replace("\n", "<br/>")}{imageTag}";

        //        MailMessageText += signatureHtml;
        //    }
        //}


        private bool CanSendReportTamplate(object parameter)
        {
            return !string.IsNullOrWhiteSpace(MailMessageText) && !string.IsNullOrWhiteSpace(MailTo) && !string.IsNullOrEmpty(MailSubject);
        }



        private async void ExecuteSendReportTemplate(object parameter)
        {
            long totalSize = AttachedFiles.Sum(f => new FileInfo(f).Length);
            if (totalSize > 20 * 1024 * 1024) // 20 MB
            {
               // MessageBox.Show("Обсяг вкладень перевищує ліміт Gmail (25 МБ).");
                CustomMessageBox.ShowCentered("Обсяг вкладень перевищує ліміт Gmail (25 МБ).", "Увага ⚠️");
                return;
            }
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {


                if (!MailHelperClass.IsValidEmailList(MailTo))
                {
                    CustomMessageBox.ShowCentered("Введіть адресу одержувача\\одержувачів поштової скриньки", "Увага ⚠️");
                    return;
                }
          
                if (!string.IsNullOrEmpty(MailCC))
                {
                    if (!MailHelperClass.IsValidEmailList(MailCC))
                    {
                        CustomMessageBox.ShowCentered("Введіть адресу копії одержувача\\одержувачів поштової скриньки", "Увага ⚠️");
                        return;
                    }
                }




              //  byte[] sigImg = SelectedSign?.Image?.Select(b => b ?? 0).ToArray();
                byte[]? sigImg = SelectedSign?.Image;
              //  byte[] sigImg = SelectedSign?.Image ?? Array.Empty<byte>();
                // Теперь мы не зависим от parameter, а берем данные из свойств VM
                await MailHelperClass.SendGmailAsync(
                    JsonKeyPath,
                    MailTo,
                    MailCC,
                    MailSubject,
                    MailBody,
                    AttachedFiles,
                    sigImg);

              //  MessageBox.Show("Лист успішно надіслано!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                CustomMessageBox.ShowCentered("Лист успішно надіслано!", "Успіх 📤");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при відправці: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }


        private void UpdateFullBodyInternal()
        {
            string signatureHtml = "";
            if (SelectedSign != null)
            {
                string imageTag = "";
                // Если есть картинка, мы НЕ вставляем её здесь как Base64
                if (SelectedSign.Image != null && SelectedSign.Image.Length > 0)
                {
                    // Используем специальный префикс cid:
                    imageTag = $"<br/><img src=\"cid:sig_image\" style=\"max-width:200px;\" />";
                }
                signatureHtml = $"<br/><br/>--<br/>{SelectedSign.Textsignature?.Replace("\n", "<br/>")}{imageTag}";
            }

            string htmlHeader = "<meta http-equiv='Content-Type' content='text/html; charset=utf-8'>";
            _mailBody = $"<html><head>{htmlHeader}</head><body>{_mailMessageText}{signatureHtml}</body></html>";
            OnPropertyChanged(nameof(MailBody));
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }





    }
}
