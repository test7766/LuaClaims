using Google.Apis.Auth.OAuth2;
using Google.Cloud.BigQuery.V2;
using LuaClaims.ClassHelper;
using LuaClaims.Model;
using LuaClaims.View;
using LuaClaims.ViewModel;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;

namespace LuaClaims.Data
{
    public class BigqueryClass
    {
        
        private static readonly string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        //   private static readonly string jsonKeyFilePath = Path.Combine(baseDirectory, @"Key\credentionalBQ.json");
        private static readonly string jsonKeyFilePath = Path.Combine(baseDirectory, "Key", "credentionalBQ.json");

        private static string projectId = "ua-prod-data-usecases";
        private static string functionCall = "`ua-prod-data-usecases.Loreal.OrderShipmentHistoryFinalJournalWPF98`(@param1, @param2)";
        private static string schemaQuery = $"SELECT * FROM {functionCall} LIMIT 0";

        //public static async Task<DataTable> LoadFromBQ(string resultZakaz, string resultArticle)
        //{
        //    var waitingWindow = new WaitingWindow();
        //    waitingWindow.Show();
        //    DataTable dt = new DataTable();
        //    try
        //    {

        //        GoogleCredential credential = GoogleCredential.FromFile(jsonKeyFilePath);
        //        BigQueryClient client = BigQueryClient.Create(projectId, credential);


        //        var parameters = new[]{
        //        new BigQueryParameter("param1", BigQueryDbType.String,resultZakaz),
        //        new BigQueryParameter("param2", BigQueryDbType.String,resultArticle)};
        //        //получаем схему
        //        BigQueryResults schemaResults = await client.ExecuteQueryAsync(schemaQuery, parameters);
        //        var schema = schemaResults.Schema;
        //        if (schema == null || schema.Fields.Count == 0)
        //        {
        //            MessageBox.Show("Не вдалося отримати схему даних. Можливо, таблиця порожня або сталася помилка.", "Інформація");
        //            return new DataTable();
        //        }
        //        // Создаем список выражений типа "SAFE_CAST(`column_name` AS STRING) AS `column_name`"
        //        var selectClauses = schema.Fields.Select(field => $"SAFE_CAST(`{field.Name}` AS STRING) AS `{field.Name}`");
        //        string finalQuery = $"SELECT {string.Join(", ", selectClauses)} FROM {functionCall}";
        //        BigQueryResults results = await client.ExecuteQueryAsync(finalQuery, parameters);


        //        // 1. Создаем колонки в DataTable на основе схемы BigQuery
        //        foreach (var field in results.Schema.Fields)
        //        {
        //            dt.Columns.Add(field.Name, typeof(string));
        //        }
        //        // 2. Наполняем строки
        //        foreach (var row in results)
        //        {
        //            DataRow dr = dt.NewRow();
        //            foreach (var field in results.Schema.Fields)
        //            {
        //                // Присваиваем значение ячейке (BigQuery возвращает объекты, приводим к строке)
        //                dr[field.Name] = row[field.Name]?.ToString() ?? string.Empty;
        //            }
        //            dt.Rows.Add(dr);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        //        return null;
        //    }
        //    finally
        //    {
        //        waitingWindow.Close();
        //    }


        //    return dt;
        //}

        public static async Task<List<OrderModel>> LoadFromBQ(string searchOrder, string searchArticle)
        {

            string processedOrder = MainWindowHelper.OrderArticleProcessing(searchOrder, true);
            string processedArticle = MainWindowHelper.OrderArticleProcessing(searchArticle, false);

            var waitingWindow = new WaitingWindow();
            waitingWindow.Show();
            var orders = new List<OrderModel>();

            try
            {
                GoogleCredential credential = GoogleCredential.FromFile(jsonKeyFilePath);
                BigQueryClient client = BigQueryClient.Create(projectId, credential);

                var parameters = new[] {
                new BigQueryParameter("param1", BigQueryDbType.String, processedOrder),
                new BigQueryParameter("param2", BigQueryDbType.String, processedArticle)
                };

                // 1. Получаем результаты
                //получаем схему
                BigQueryResults schemaResults = await client.ExecuteQueryAsync(schemaQuery, parameters);
                var schema = schemaResults.Schema;
                if (schema == null || schema.Fields.Count == 0)
                {
                    MessageBox.Show("Не вдалося отримати схему даних. Можливо, таблиця порожня або сталася помилка.", "Інформація");
                    return new List<OrderModel>();
                }
                // Создаем список выражений типа "SAFE_CAST(`column_name` AS STRING) AS `column_name`"
                var selectClauses = schema.Fields.Select(field => $"SAFE_CAST(`{field.Name}` AS STRING) AS `{field.Name}`");
                string finalQuery = $"SELECT {string.Join(", ", selectClauses)} FROM {functionCall}";
                BigQueryResults foundResultsBQ = await client.ExecuteQueryAsync(finalQuery, parameters);

                // 3. Собираем всё найденное в словарь для быстрого поиска по паре (Заказ, Артикул)
                var foundDataLookup = new Dictionary<(string, string), OrderModel>();
                DataTable dt1 = new DataTable();
                foreach (var field in foundResultsBQ.Schema.Fields)
                {
                    dt1.Columns.Add(field.Name, typeof(object));
                }

                foreach (var row in foundResultsBQ)
                {
                    DataRow dr1 = dt1.NewRow();
                    foreach (var field in foundResultsBQ.Schema.Fields)
                    {
                        dr1[field.Name] = row[field.Name];
                    }


                    OrderModel model = Mapers.MapRowToOrderModel(dr1);
                    var key = (model.OrderNumber?.Trim() ?? "", model.Article?.Trim() ?? "");

                    // Если BQ вернул дубликаты, оставляем первый встречный
                    if (!foundDataLookup.ContainsKey(key))
                    {
                        foundDataLookup.Add(key, model);
                    }
                }

                //string[] zakazArr =    processedOrder.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                //string[] articlesArr = processedArticle.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

                string[] zakazArr = processedOrder.Split(new[] { Environment.NewLine, "," }, StringSplitOptions.RemoveEmptyEntries);
                string[] articlesArr = processedArticle.Split(new[] { Environment.NewLine, "," }, StringSplitOptions.RemoveEmptyEntries);






                // 4. Итерируемся по ИСХОДНЫМ массивам, чтобы сохранить порядок и добавить заглушки
                for (int i = 0; i < zakazArr.Length; i++)
                {
                //    string searchedZakaz = zakazArr[i]?.Substring(0, zakazArr[i].Length - 2) ?? "";
                    string searchedZakaz = Regex.Replace(zakazArr[i] ?? "", @"\|.*", "").Trim();

                //    string searchedArticle = articlesArr[i]?.Substring(0, articlesArr[i].Length - 2) ?? "";
                    string searchedArticle = Regex.Replace(articlesArr[i] ?? "", @"\|.*", "").Trim();

                    var searchedPair = (searchedZakaz, searchedArticle);

                    if (foundDataLookup.TryGetValue(searchedPair, out OrderModel foundModel))
                    {
                        // НАЙДЕНО: Добавляем модель из BQ
                        foundModel.State = OrderState.Added;
                        orders.Add(foundModel);
             
                    }
                    else
                    {
                        // НЕ НАЙДЕНО: Создаем новую модель-заглушку
                        orders.Add(new OrderModel
                        {
                            OrderNumber = searchedZakaz,
                            Article = searchedArticle,
                            Comments = "НЕ ЗНАЙДЕНО В BQ",
                            State = OrderState.Added
                        });
                    }
                }


                // Закрываем WaitingWindow
            //   waitingWindow.Close();

                // Определяем позицию (левый край главного окна + небольшой отступ)
                double x = App.Current.MainWindow.Left + 20;
                double y = App.Current.MainWindow.Top + 100;

                // Вызываем стильное уведомление
                CustomMessageBox.ShowCentered(
                    $"Знайдено: {foundResultsBQ.Count()} записів",
                    "Успіх"
                );

              // MessageBox.Show($"Знайдено записів: {foundResultsBQ.Count()}");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка BigQuery: {ex.Message}", "Помилка");
                return new List<OrderModel>();
            }
            finally
            {
                waitingWindow.Close();
            }
            return orders;
        }









    }
}
