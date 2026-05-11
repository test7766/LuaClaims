using ClosedXML.Excel;
using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using LuaClaims.View;
using LuaClaims.ViewModel;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml;

namespace LuaClaims.ClassHelper
{
   public class MainWindowHelper
    {

        //Загрузка начального datagrid колонок
        public static void ConfigureDataGridColumns(DataGrid dataGrid, FrameworkElement allColumnsSource, string resourceName, List<string> headers)
        {
            dataGrid.Columns.Clear();


            // Загружаем все возможные колонки из ресурсов
            var allColumns = (DataGridColumn[])allColumnsSource.FindResource(resourceName);
            var columnsLookup = allColumns.ToDictionary(c => c.SortMemberPath?.ToString() ?? "");

       

            // --- ОСНОВНАЯ ЛОГИКА ---
            // Если список headers пуст, добавляем все колонки подряд
            if (headers == null || headers.Count == 0)
            {
                foreach (var column in allColumns)
                {
                    dataGrid.Columns.Add(column);
                }
            }
            // Если список headers предоставлен, добавляем только нужные колонки в указанном порядке
            else
            {
                // Проходим по списку требуемых заголовков
                foreach (string headerName in headers)
                {
                    // Ищем колонку с таким заголовком в нашем словаре
                    if (columnsLookup.TryGetValue(headerName, out DataGridColumn? columnToAdd))
                    {
                        // Если нашли, добавляем ее в DataGrid
                        dataGrid.Columns.Add(columnToAdd);
                    }
                }
            }
        }




        public static void UpdateDataGridColumns(DataGrid bqGrid, DataTable dt)
        {
            //для переноса текста
            Style wrappingStyle = new Style(typeof(TextBlock));
            wrappingStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));

            if (bqGrid == null || dt == null) return;

            bqGrid.Columns.Clear();

            // 1. Получаем карту перевода из XAML ресурсов
            var resourceHeaders = Mapers.GetResourceHeaders();

            // Получение словарья заголовков из ресурсов 
            foreach (DataColumn column in dt.Columns)
            {
                // 2. Ищем красивое имя. Если его нет в ресурсах, берем ColumnName из БД
                string friendlyHeader = resourceHeaders.TryGetValue(column.ColumnName, out var header)
                                        ? header
                                        : column.ColumnName;

                var dgColumn = new DataGridTextColumn
                {
                    Header = friendlyHeader,
                    Binding = new Binding(column.ColumnName)
                    {
                        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                    },
                    ElementStyle = wrappingStyle

                };

                // 3. Форматирование даты
                if (column.DataType == typeof(DateTime) || column.ColumnName.ToLower().Contains("date"))
                {
                    dgColumn.Binding.StringFormat = "dd.MM.yyyy HH:mm:ss";
                }

                bqGrid.Columns.Add(dgColumn);
            }
        }


 




        ////обновление второго грида колонками и даними
        //public static void UpdateDataGridColumns(DataGrid bqGrid, DataTable dt)
        //{
        //    //для переноса текста
        //    Style wrappingStyle = new Style(typeof(TextBlock));
        //    wrappingStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));

        //    if (bqGrid == null || dt == null) return;

        //    bqGrid.Columns.Clear();

        //    // 1. Получаем карту перевода из XAML ресурсов
        //    var resourceHeaders = Mapers.GetResourceHeaders();

        //    // Получение словарья заголовков из ресурсов 
        //    foreach (DataColumn column in dt.Columns)
        //    {
        //        // 2. Ищем красивое имя. Если его нет в ресурсах, берем ColumnName из БД
        //        string friendlyHeader = resourceHeaders.TryGetValue(column.ColumnName, out var header)
        //                                ? header
        //                                : column.ColumnName;

        //        var dgColumn = new DataGridTextColumn
        //        {
        //            Header = friendlyHeader,
        //            Binding = new Binding(column.ColumnName)
        //            {
        //                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        //            },
        //            ElementStyle = wrappingStyle

        //        };

        //        // 3. Форматирование даты
        //        if (column.DataType == typeof(DateTime) || column.ColumnName.ToLower().Contains("date"))
        //        {
        //            dgColumn.Binding.StringFormat = "dd.MM.yyyy HH:mm:ss";
        //        }

        //        bqGrid.Columns.Add(dgColumn);
        //    }
        //}









        /// <summary>
        /// If it's an order, there are always two zeros in front; if it's an article number, there's always a transliteration of the words.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="hasNull"></param>
        /// <returns>sting.Exemple Order: 002345|0,003456|1,003456|2
        /// Exemple Article: 002345|0,003456|1,003456|2</returns>
        public static string OrderArticleProcessing(string data,bool hasNull)
        {
            string[] splDataArr = data.Split(new[] { Environment.NewLine, "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(s => s.Trim()) // Удаляет пробелы в начале и в конце
                           .Where(s => !string.IsNullOrWhiteSpace(s)) // Убирает строки, состоящие только из пробелов
                           .ToArray();

            if (hasNull)
            {
                //добавление нулей!!!!!!!!!!!
                for (int i = 0; i < splDataArr.Length; i++)
                {
                    if (splDataArr[i].StartsWith("00")) continue;
                

                    splDataArr[i] = splDataArr[i].StartsWith("0") ? $"0{splDataArr[i].Trim()}" : $"00{splDataArr[i].Trim()}";
                }

            }
            else
            {
                splDataArr = Mapers.TransliterateArray(splDataArr); // Транслитерация-------------------------------------------------------------!
            }

            return string.Join(",", splDataArr.Select((art, index) => $"{art}|{index}"));
        }








        //// Вспомогательный метод для конвертации типов
        //public static object ConvertValue(string value, Type targetType)
        //{
        //    // 1. Обработка пустых значений
        //    if (string.IsNullOrWhiteSpace(value))
        //    {
        //        // Для Nullable типов и строк возвращаем null, для DataTable - DBNull
        //        return targetType.IsGenericType || targetType == typeof(string) ? null : DBNull.Value;
        //    }

        //    // 2. Получаем реальный тип (если тип Nullable<double>, получим double)
        //    Type actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        //    // 3. Обработка дат
        //    bool isDate = DateTime.TryParse(value, out DateTime parsedDate);
        //    if (actualType == typeof(DateTime))
        //    {
        //        return isDate ? parsedDate : (object)null;
        //    }
        //    if (targetType == typeof(string) && isDate)
        //    {
        //        return parsedDate.ToString("dd.MM.yyyy");
        //    }

        //    // 4. Специальная обработка для дробных чисел (double, decimal, float)
        //    if (actualType == typeof(double) || actualType == typeof(decimal) || actualType == typeof(float))
        //    {
        //        // Заменяем точку на запятую (или наоборот) в зависимости от текущей культуры
        //        string normalizedValue = value.Replace('.', ',').Replace(" ", "");
        //        if (double.TryParse(normalizedValue, out double result))
        //        {
        //            return Convert.ChangeType(result, actualType);
        //        }
        //    }

        //    // 5. Стандартная конвертация для остальных типов (int, и т.д.)
        //    try
        //    {
        //        return Convert.ChangeType(value, actualType);
        //    }
        //    catch
        //    {
        //        return null;
        //    }
        //}

        public static object? ConvertValue(string value, Type targetType)
        {
            // Если строка пустая или состоит из пробелов - сразу возвращаем null
            if (string.IsNullOrWhiteSpace(value) || value.Trim() == "")
                return null;

            Type actualType = Nullable.GetUnderlyingType(targetType) ?? targetType;

            try
            {
                if (actualType == typeof(DateTime))
                {
                    if (DateTime.TryParse(value, out DateTime dt)) return dt;
                    return null;
                }

                if (actualType == typeof(double))
                {
                    // Заменяем точку на запятую для локали и убираем пробелы
                    string cleanValue = value.Replace('.', ',').Trim();
                    if (double.TryParse(cleanValue, out double d)) return d;
                    return null;
                }

                if (actualType == typeof(int))
                {
                    if (int.TryParse(value.Trim(), out int i)) return i;
                    return null;
                }

                return Convert.ChangeType(value, actualType);
            }
            catch
            {
                return null; // Вместо ошибки возвращаем null
            }
        }









        /// <summary>
        /// <para>/логика для нажатия клавиши ctrl+c ctrl+v COPIPAST  с использованием ObservableCollection</para>
        /// <para>копирование аналогично с microsoft Excel</para>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void HandleDataGridCopyPaste(object sender, KeyEventArgs e)
        {
            // 1. Проверяем нажатие Ctrl+V
            if (e.Key == System.Windows.Input.Key.V && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                var grid = sender as DataGrid;
                if (grid == null || grid.IsReadOnly) return;

                string clipboardText = Clipboard.GetText();
                if (string.IsNullOrEmpty(clipboardText)) return;

                // Разбиваем текст на строки
                string[] rows = clipboardText.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                var selectedCells = grid.SelectedCells;
                if (selectedCells.Count == 0) return;

                // Определяем начальную точку (верхняя левая ячейка из выделенных)
                var startCell = selectedCells[0];
                int startRowIndex = grid.Items.IndexOf(startCell.Item);
                int startColumnIndex = startCell.Column.DisplayIndex;

                for (int i = 0; i < rows.Length; i++)
                {
                    int currentRowIndex = startRowIndex + i;
                    if (currentRowIndex >= grid.Items.Count) break;

                    string[] cellValues = rows[i].Split('\t');

                    // Получаем объект модели из строки грида
                    var rowItem = grid.Items[currentRowIndex] as OrderModel;
                    if (rowItem == null) continue;

                    for (int j = 0; j < cellValues.Length; j++)
                    {
                        int currentColumnIndex = startColumnIndex + j;
                        if (currentColumnIndex >= grid.Columns.Count) break;

                        var column = grid.Columns[currentColumnIndex];
                        if (column.IsReadOnly) continue;

                        string propertyName = "";
                        // Получаем имя свойства из Binding или ClipboardContentBinding
                        if (column is DataGridBoundColumn boundColumn && boundColumn.Binding is Binding b)
                        {
                            propertyName = b.Path.Path;
                        }
                        else if (column.ClipboardContentBinding is Binding cb)
                        {
                            propertyName = cb.Path.Path;
                        }

                        if (!string.IsNullOrEmpty(propertyName))
                        {
                            try
                            {
                                var propInfo = typeof(OrderModel).GetProperty(propertyName);
                                if (propInfo != null && propInfo.CanWrite)
                                {
                                    Type targetType = propInfo.PropertyType;

                                    // Используем ваш метод конвертации
                                    object convertedValue = ConvertValue(cellValues[j], targetType);

                                    // Записываем значение (вызывает сеттер и MarkAsModified)
                                    propInfo.SetValue(rowItem, convertedValue);
                                }
                            }
                            catch { /* Ошибка формата игнорируется или логируется */ }
                        }
                    }
                }
                // Сообщаем WPF, что мы сами обработали вставку
                e.Handled = true;
            }
        }




        /// <summary>
        /// <para>Видиление строки: в первой строке колонка ID двойной клик .</para>
        /// <para>Видиление несколько строк: в первой строке колонка ID ctr + клик .</para>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public static void DataGridRowSelection(object sender, MouseButtonEventArgs e)
        {
            var dataGrid = (DataGrid)sender;

            // ищем ячейку, по которой кликнули
            var cell = e.OriginalSource as DependencyObject;
            while (cell != null && !(cell is DataGridCell))
                cell = VisualTreeHelper.GetParent(cell);

            if (cell is DataGridCell dgCell && dgCell.Column.DisplayIndex == 0)
            {
                var row = DataGridRow.GetRowContainingElement(dgCell);
                if (row != null)
                {
                    // если Ctrl НЕ зажат → чистим выделение
                    if ((Keyboard.Modifiers & ModifierKeys.Control) == 0)
                    {
                        dataGrid.SelectedCells.Clear();
                    }

                    // добавляем в выделение все ячейки строки
                    foreach (var column in dataGrid.Columns)
                    {
                        var item = row.Item;
                        var cellInfo = new DataGridCellInfo(item, column);

                        // если Ctrl зажат и ячейки уже выделены → снимаем выделение
                        if ((Keyboard.Modifiers & ModifierKeys.Control) != 0 &&
                            dataGrid.SelectedCells.Contains(cellInfo))
                        {
                            dataGrid.SelectedCells.Remove(cellInfo);
                        }
                        else
                        {
                            dataGrid.SelectedCells.Add(cellInfo);
                        }
                    }
                }
            }

        }



        #region     DeleteCellsRows
        /// <summary>
        /// <para>Удаление ячейки или нескольких выделенных ячеек.</para>
        /// <para>Удаление строки или нескольких выделенных строк.</para>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <param name="viewModel"></param>
        /// <param name="dataGridMS"></param>
        public static void DeleteCellsRows(object sender, KeyEventArgs e, MainViewModel viewModel, DataGrid dataGridMS)
        {

            if (e.Key == System.Windows.Input.Key.Delete)
            {
              
                var selectedCells = dataGridMS.SelectedCells;

                if (selectedCells.Count == 0) return;

                // 1. Группируем ячейки по объектам (строкам)
                var groupedByItem = selectedCells.GroupBy(c => c.Item).ToList();

                // 2. Определяем, есть ли хотя бы одна полностью выделенная строка
                bool hasFullRows = groupedByItem.Any(g => g.Count() == dataGridMS.Columns.Count);

                // 3. Если есть целые строки — спрашиваем подтверждение
                if (hasFullRows)
                {
                    int rowsCount = groupedByItem.Count(g => g.Count() == dataGridMS.Columns.Count);
                    //var result = MessageBox.Show(
                    //    $"Ви впевнені, що хочете видалити {rowsCount} записів?",
                    //    "Підтвердження видалення",
                    //    MessageBoxButton.YesNo,
                    //    MessageBoxImage.Question);
                    //if (result != MessageBoxResult.Yes)
                    //{
                    //    e.Handled = true;
                    //    return; // Пользователь отказался удалять строки
                    //}

                    bool result = CustomMessageBoxYesNo.Show(
                       $"Ви впевнені, що хочете видалити {rowsCount} записів?",
                       "Підтвердження видалення",
                       isWarning: true );

                    if (!result)
                    {
                        e.Handled = true;
                        return; 
                    }


                }

            //    4.Выполняем удаление / очистку
                if (viewModel!=null)
                {
                    // Используем ToList(), чтобы избежать ошибки при изменении коллекции во время перебора
                    foreach (var group in groupedByItem)
                    {
                        var item = group.Key;

                        if (group.Count() == dataGridMS.Columns.Count)
                        {
                            var order = item as OrderModel;
                            if (order != null)
                            {
                                order.State = OrderState.Deleted; // Помечаем
                                viewModel._deletedOrders.Add(order); // Добавляем в список на удаление
                                viewModel.OrdersMS.Remove(order); // Убираем из видимости
                            }
                        }
                        else
                        {
                            // ОЧИСТКА ОТДЕЛЬНЫХ ЯЧЕЕК (без подтверждения)
                            foreach (var cellInfo in group)
                            {
                                ClearCellValue(item, cellInfo.Column);
                            }
                        }
                    }
                }

                e.Handled = true;
            }
        }


        // Вспомогательный метод для очистки значения в ячейке
        private static void ClearCellValue(object item, DataGridColumn column)
        {
            string propertyName = null;

            // 1. Если это обычная колонка (Text, CheckBox и т.д.)
            if (column is DataGridBoundColumn boundColumn && boundColumn.Binding is Binding binding)
            {
                propertyName = binding.Path.Path;
                if(propertyName == "ID") return;
                

            }
            // 2. Если это TemplateColumn (как ваша дата), берем имя из SortMemberPath
            else if (!string.IsNullOrEmpty(column.SortMemberPath))
            {
                propertyName = column.SortMemberPath;
            }

            if (!string.IsNullOrEmpty(propertyName))
            {
                var prop = item.GetType().GetProperty(propertyName);
                if (prop != null && prop.CanWrite)
                {
                    // Пытаемся установить null (для string или Nullable<DateTime>)
                    // Если тип значимый (например, DateTime без ?), нужно использовать Activator
                    try
                    {
                        prop.SetValue(item, null);
                    }
                    catch
                    {
                        // Если свойство не поддерживает null (например, обычный DateTime),
                        // устанавливаем значение по умолчанию (01.01.0001)
                        prop.SetValue(item, Activator.CreateInstance(prop.PropertyType));
                    }
                }
            }
        }
        #endregion



        public static void ExportDataGridToCsv(DataGrid dataGrid, string filePath)
        {
            // 1. Получаем только видимые колонки в том порядке, в котором они на экране
            var columns = dataGrid.Columns
                .Where(c => c.Visibility == Visibility.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            StringBuilder sb = new StringBuilder();

            // 2. Формируем заголовок (Header)
            var headers = columns.Select(c => c.Header?.ToString() ?? "").ToArray();
            sb.AppendLine(string.Join(";", headers)); // Используем ";" для корректного открытия в Excel

            // 3. Перебираем строки, которые прошли фильтр (Items)
            foreach (var item in dataGrid.Items)
            {
                var rowValues = new List<string>();

                foreach (var col in columns)
                {
                    string cellValue = "";

                    // Пытаемся достать значение через Binding
                    if (col is DataGridTextColumn textCol && textCol.Binding is Binding binding)
                    {
                        var propertyName = binding.Path.Path;
                        var prop = item.GetType().GetProperty(propertyName);
                        cellValue = prop?.GetValue(item)?.ToString() ?? "";
                    }
                    // Если это другой тип колонки, можно добавить SortMemberPath как запасной вариант
                    else if (!string.IsNullOrEmpty(col.SortMemberPath))
                    {
                        var prop = item.GetType().GetProperty(col.SortMemberPath);
                        cellValue = prop?.GetValue(item)?.ToString() ?? "";
                    }

                    // Очищаем значение от символов переноса строки и разделителей
                    cellValue = cellValue.Replace(";", " ").Replace("\r", " ").Replace("\n", " ");
                    rowValues.Add(cellValue);
                }

                sb.AppendLine(string.Join(";", rowValues));
            }

            // 4. Сохраняем файл в кодировке UTF-8 с BOM (чтобы Excel понимал кириллицу)
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        //public static void ExportDataGridToExcel(DataGrid dataGrid, string filePath)
        //{
        //    // 1. Получаем только видимые колонки в порядке их отображения (DisplayIndex)
        //    var columns = dataGrid.Columns
        //        .Where(c => c.Visibility == Visibility.Visible)
        //        .OrderBy(c => c.DisplayIndex)
        //        .ToList();

        //    using (var workbook = new XLWorkbook())
        //    {
        //        var worksheet = workbook.Worksheets.Add("ExportedData");

        //        // 2. Формируем заголовки
        //        for (int i = 0; i < columns.Count; i++)
        //        {
        //            var cell = worksheet.Cell(1, i + 1);
        //            cell.Value = columns[i].Header?.ToString() ?? "";
        //            cell.Style.Font.Bold = true;
        //            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
        //        }

        //        // 3. Заполняем данными
        //        int rowIndex = 2;
        //        foreach (var item in dataGrid.Items)
        //        {
        //            for (int i = 0; i < columns.Count; i++)
        //            {
        //                var col = columns[i];
        //                string cellValue = "";

        //                // Извлекаем значение через Binding или SortMemberPath
        //                if (col is DataGridTextColumn textCol && textCol.Binding is Binding binding)
        //                {
        //                    var prop = item.GetType().GetProperty(binding.Path.Path);
        //                    if (prop != null && prop.PropertyType == typeof(DateTime))
        //                    {
        //                        var value = prop.GetValue(item);
        //                        cellValue = value != null
        //                                        ? ((DateTime)value).ToString("dd.MM.yyyy")
        //                                        : "";
        //                    }
        //                    else
        //                    {
        //                        cellValue = prop?.GetValue(item)?.ToString() ?? "";
        //                    }






        //                }
        //                else if (!string.IsNullOrEmpty(col.SortMemberPath))
        //                {
        //                    var prop = item.GetType().GetProperty(col.SortMemberPath);


        //                    cellValue = prop?.GetValue(item)?.ToString() ?? "";


        //                }

        //                worksheet.Cell(rowIndex, i + 1).Value = cellValue;
        //            }
        //            rowIndex++;
        //        }

        //        // 4. Автоподбор ширины колонок для красоты
        //        worksheet.Columns().AdjustToContents();

        //        // 5. Сохраняем файл
        //        workbook.SaveAs(filePath);
        //    }
        //}


        public static void ExportDataGridToExcel(DataGrid dataGrid, string filePath)
        {
            var waitingWindow = new WaitingWindow();
            waitingWindow.Show();
            try
            {


                var columns = dataGrid.Columns
                    .Where(c => c.Visibility == Visibility.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("ExportedData");

                    // 1. Заголовки
                    for (int i = 0; i < columns.Count; i++)
                    {
                        var cell = worksheet.Cell(1, i + 1);
                        cell.Value = columns[i].Header?.ToString() ?? "";
                        cell.Style.Font.Bold = true;
                        cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    }

                    // 2. Данные
                    int rowIndex = 2;
                    foreach (var item in dataGrid.Items)
                    {
                        // Пропускаем заглушку для новой строки, если она есть
                        if (item.ToString() == "{NewItemPlaceholder}") continue;

                        for (int i = 0; i < columns.Count; i++)
                        {
                            var col = columns[i];
                            var currentCell = worksheet.Cell(rowIndex, i + 1);

                            // Определяем имя свойства
                            string propertyName = "";
                            if (col is DataGridTextColumn textCol && textCol.Binding is Binding binding)
                                propertyName = binding.Path.Path;
                            else
                                propertyName = col.SortMemberPath;

                            if (!string.IsNullOrEmpty(propertyName))
                            {
                                var prop = item.GetType().GetProperty(propertyName);
                                if (prop != null)
                                {
                                    var value = prop.GetValue(item);

                                    // ПРОВЕРКА НА ТИП DATETIME
                                    if (value is DateTime dt)
                                    {
                                        currentCell.Value = dt; // Передаем объект даты
                                        currentCell.Style.DateFormat.Format = "dd.mm.yyyy"; // Формат для Excel
                                    }
                                    else
                                    {
                                        // Для остальных типов просто приводим к строке
                                        currentCell.Value = value?.ToString() ?? "";
                                    }
                                }
                            }
                        }
                        rowIndex++;
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(filePath);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Пимилка експорту");
            }
            finally
            {
                waitingWindow.Close();
            }    

        }











    }


}
