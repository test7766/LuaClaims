//using LuaClaims.Data;
//using LuaClaims.Data.Repo;
//using LuaClaims.ViewModel;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using System.IO;
//using System.Windows;

//namespace LuaClaims
//{

//    public partial class App : Application
//    {

//        private readonly IHost _host;

//        public App()
//        {
//            _host = Host.CreateDefaultBuilder()
//                .ConfigureAppConfiguration((context, config) =>
//                {
//                    // Использование текущего каталога для поиска appsettings.json.
//                    // Файл должен быть скопирован в выходной каталог при сборке (Copy to Output Directory = Copy always/if newer).
//                    config.SetBasePath(Directory.GetCurrentDirectory());
//                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
//                })
//                .ConfigureServices((context, services) =>
//                {
//                    // 2. Регистрация DbContext
//                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
//                    services.AddDbContext<AppDbContext>(options =>
//                        options.UseSqlServer(connectionString)
//                    );

//                    // 3. Регистрация репозиториев (Transient для безопасности в WPF)
//                    services.AddTransient<IOrderRepository, OrderRepository>();

//                    services.AddTransient<IColumnTemplateRepository, ColumnTemplateRepository>();

//                    // 4. Регистрация сервиса инициализации (Transient)
//                    services.AddTransient<DbInitializer>(); // 

//                    //// 5. Регистрация главного окна 
//                    services.AddTransient<MainWindow>();


//                    // 6. Регистрация ViewModel (Важно!)
//                    services.AddTransient<MainViewModel>();

//                    services.AddTransient<ColumnsTemplate>(); // Окно
//                    services.AddTransient<ColumnsTemplateVM>(); // Логика окна




//                })
//                .Build();



//        }

//        protected override async void OnStartup(StartupEventArgs e)
//        {
//            await _host.StartAsync();

//            // Инициализация БД и миграций
//            //using (var scope = _host.Services.CreateScope())
//            //{
//            //    var initializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
//            //    await initializer.Initialize();
//            //}

//            // Получение MainWindow через DI
//            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
//              mainWindow.Show();

//            base.OnStartup(e);
//            // Устанавливаем украинскую локаль для всего приложения, 
//            // чтобы формат dd.MM.yyyy понимался автоматически
//            var culture = new System.Globalization.CultureInfo("uk-UA");
//            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
//            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;

//            FrameworkElement.LanguageProperty.OverrideMetadata(
//                typeof(FrameworkElement),
//                new FrameworkPropertyMetadata(
//                    System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag)));

//        }

//        protected override async void OnExit(ExitEventArgs e)
//        {
//            using (_host)
//            {
//                await _host.StopAsync();
//            }
//            base.OnExit(e);
//        }


//    }

//}



using LuaClaims.Data;
using LuaClaims.Data.Repo;
using LuaClaims.View;
using LuaClaims.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Windows;

namespace LuaClaims
{
    public partial class App : Application
    {
        // 1. Делаем поле статическим, чтобы оно жило на уровне класса
        private static IHost? _host;

        // 2. Добавляем публичное свойство для доступа из MainWindow
        public static IHost Host => _host ?? throw new InvalidOperationException("Host is not initialized");

        public App()
        {
            // Используем статический метод создания хоста
            _host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory());
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    // Регистрация DbContext
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlServer(connectionString),
                        ServiceLifetime.Transient
                    );

                    // Регистрация репозиториев
                    services.AddTransient<IOrderRepository, OrderRepository>();
                    services.AddTransient<IColumnTemplateRepository, ColumnTemplateRepository>();
                    services.AddTransient<IMailSignRepository, MailSignRepository>();
                    services.AddTransient<IUserMailListRepository, UserMailListRepository>();

                    // Регистрация сервиса инициализации
                    services.AddTransient<DbInitializer>();

                    // Регистрация окон
                    services.AddTransient<MainWindow>();
                    services.AddTransient<ColumnsTemplate>();
                    services.AddTransient<SendingMailWindow>();
                    services.AddTransient<MailSignWindow>();
                    services.AddTransient<UserMailListWindow>();
                    services.AddTransient<WindowArchiveFilter>();

                    // Регистрация ViewModel
                    services.AddTransient<MainViewModel>();
                    services.AddTransient<ColumnsTemplateVM>();
                    services.AddTransient<SendingMailVM>();
                    services.AddTransient<MailSignVM>();
                    services.AddTransient<UserMailListVM>();
                    services.AddTransient<ArchiveFilterVM>();


                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            // Здесь используем _host напрямую
            await _host!.StartAsync();


            //>>>>>>>>>>>>>>>>>>>>>>>>>>>>>Create UPDATE DB<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<< Fianalize Migration
            //using (var scope = _host.Services.CreateScope())
            //{
            //    var initializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
            //    await initializer.Initialize();
            //}



            // Получение MainWindow через DI
            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);

            // Настройка локали
            var culture = new System.Globalization.CultureInfo("uk-UA");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(
                    System.Windows.Markup.XmlLanguage.GetLanguage(culture.IetfLanguageTag)));
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }
            base.OnExit(e);
        }
    }
}