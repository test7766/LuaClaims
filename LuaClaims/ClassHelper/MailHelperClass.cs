using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LuaClaims.ClassHelper
{
    public class MailHelperClass
    {


        /// <summary>
        /// <para>Генерация datagrid ---> HTML </para>
        /// </summary>
        /// <param name="dataGrid"></param>
        /// <returns></returns>

        public static string ExportDataGridToHtml(DataGrid dataGrid)
        {
            var columns = dataGrid.Columns
                .Where(c => c.Visibility == Visibility.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<table border='1' style='border-collapse: collapse; font-family: Calibri, sans-serif; width: 100%;'>");

            // Заголовок таблицы
            sb.AppendLine("  <tr style='background-color: #f2f2f2;'>");
            foreach (var col in columns)
            {
                sb.AppendLine($"    <th style='padding: 8px; text-align: left;'>{col.Header}</th>");
            }
            sb.AppendLine("  </tr>");

            // Данные
            foreach (var item in dataGrid.Items)
            {
                sb.AppendLine("  <tr>");
                foreach (var col in columns)
                {
                    string cellValue = "";
                    if (col is DataGridTextColumn textCol && textCol.Binding is Binding binding)
                    {
                        var prop = item.GetType().GetProperty(binding.Path.Path);
                        cellValue = prop?.GetValue(item)?.ToString() ?? "";
                    }
                    sb.AppendLine($"    <td style='padding: 8px;'>{cellValue}</td>");
                }
                sb.AppendLine("  </tr>");
            }
            sb.AppendLine("</table>");

            return sb.ToString();
        }


        public static async Task SendGmailAsync(string jsonKeyPath, string to, string cc, string subject, string htmlBody, ObservableCollection<string> attachments, byte[] signatureImage = null)
        {
            string[] Scopes = { GmailService.Scope.GmailSend };
            UserCredential credential;

            using (var stream = new FileStream(jsonKeyPath, FileMode.Open, FileAccess.Read))
            {
                string credPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TokenStore");

                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true));
            }

            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "LuaClaims App",
            });

            var message = new MimeMessage();

            // ИСПРАВЛЕНИЕ: Не используем "me" здесь, MimeKit это не проглотит.
            // Можно просто указать заглушку, Google подставит реальный email сам.
            message.From.Add(new MailboxAddress("LuaClaims App", "noreply.ua@fmlogistic.com"));

            // Для поля "TO" (Кому)
            if (!string.IsNullOrWhiteSpace(to))
            {
                // InternetAddressList.Parse корректно обработает строку вида "a@b.com; c@d.com"
                var addresses = InternetAddressList.Parse(to.Replace(";", ","));
                message.To.AddRange(addresses);
            }

            // Для поля "CC" (Копия)
            if (!string.IsNullOrWhiteSpace(cc))
            {
                var addresses = InternetAddressList.Parse(cc.Replace(";", ","));
                message.Cc.AddRange(addresses);
            }
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder();

            // ВАЖНО: Убедитесь, что в htmlBody кириллица обернута в <html> со специальным мета-тегом,
            // как мы обсуждали ранее, чтобы избежать проблем с кодировкой.
            bodyBuilder.HtmlBody = htmlBody;

            // Работа с картинкой подписи
            if (signatureImage != null && signatureImage.Length > 0)
            {
                // Добавляем как связанный ресурс (Inline)
                var image = bodyBuilder.LinkedResources.Add("signature.png", signatureImage);

                // ИСПРАВЛЕНИЕ: Для максимальной совместимости
                image.ContentId = "sig_image";
                image.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);
            }

            // Добавляем вложения
            if (attachments != null)
            {
                foreach (var file in attachments)
                {
                    if (!string.IsNullOrEmpty(file) && File.Exists(file))
                        bodyBuilder.Attachments.Add(file);
                }
            }

            message.Body = bodyBuilder.ToMessageBody();

            using (var ms = new MemoryStream())
            {
                // Принудительно используем UTF-8 при записи в поток
                await message.WriteToAsync(ms);

                var rawMessage = Convert.ToBase64String(ms.ToArray())
                    .Replace('+', '-')
                    .Replace('/', '_')
                    .Replace("=", "");

                var gmailMessage = new Message { Raw = rawMessage };
                await service.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();
            }
        }


        //public static ImageSource BytesToImage(byte?[] bytes)
        //{
        //    if (bytes == null || bytes.Length == 0) return null;
        //    try
        //    {
        //        byte[] rawBytes = bytes.Select(b => b ?? 0).ToArray();
        //        var image = new BitmapImage();
        //        using (var ms = new MemoryStream(rawBytes))
        //        {
        //            image.BeginInit();
        //            image.CacheOption = BitmapCacheOption.OnLoad;
        //            image.StreamSource = ms;
        //            image.EndInit();
        //        }
        //        return image;
        //    }
        //    catch { return null; }
        //}

        public static ImageSource BytesToImage(byte[]? bytes) // Принимает byte[]?
        {
            if (bytes == null || bytes.Length == 0) return null;

            using (var ms = new MemoryStream(bytes))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = ms;
                image.EndInit();
                return image;
            }
        }





        public static bool IsValidEmailList(string emailInput)
        {
            if (string.IsNullOrWhiteSpace(emailInput))
                return false;

            // 1. Разделяем строку по символам ';' и ','
            // убирает лишние пробелы или двойные разделители для .net9  (TrimEntries)
            string[] emails = emailInput.Split(new[] { ';', ',' },StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var email in emails)
            {
                // 2. Убираем лишние пробелы по краям каждого адреса
                string trimmedEmail = email.Trim();

                // 3. Проверяем конкретный адрес
                if (!IsValidSingleEmail(trimmedEmail))
                {
                    return false; // Если хотя бы один адрес неверный — вся строка невалидна
                }
            }

            return true;
        }

        private static bool IsValidSingleEmail(string email)
        {
            try
            {
                // Используем системный класс для проверки формата
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }






    }
}
