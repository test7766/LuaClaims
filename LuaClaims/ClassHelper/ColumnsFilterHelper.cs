using LuaClaims.Data.Repo;
using LuaClaims.Model.DataModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace LuaClaims.ClassHelper
{
   public class ColumnsFilterHelper
    {

        //public static Dictionary<string, string> GetHeaderMapping(object resorceElement)
        //{
        //    var mapping = new Dictionary<string, string>();

        //    // Получаем массив колонок из ресурсов по ключу x:Key="mssqlGrig"
        //    // Предполагается, что ресурс доступен в области видимости (Application или Window)
        //    if (resorceElement is Array columns)
        //    {
        //        foreach (var column in columns)
        //        {
        //            if (column is DataGridTextColumn textColumn && textColumn.Binding is Binding binding)
        //            {
        //                // Извлекаем имя свойства из Binding (например, из "{Binding OrderNumber}" получим "OrderNumber")
        //                string propertyName = binding.Path.Path;
        //                string headerText = textColumn.Header?.ToString() ?? propertyName;

        //                if (!mapping.ContainsKey(propertyName))
        //                {
        //                    mapping.Add(propertyName, headerText);
        //                }
        //            }
        //        }
        //    }
        //    return mapping;
        //}
        public static Dictionary<string, string> GetHeaderMapping(object resorceElement)
        {
            var mapping = new Dictionary<string, string>();

            if (resorceElement is Array columns)
            {
                foreach (var column in columns)
                {
                    if (column is DataGridColumn gridColumn)
                    {
                        string propertyName = null;

                        // 1. Если это текстовая колонка - берем из Binding
                        if (gridColumn is DataGridTextColumn textCol && textCol.Binding is Binding binding)
                        {
                            propertyName = binding.Path.Path;
                        }
                        // 2. Если это шаблонная колонка - берем из SortMemberPath
                        else if (!string.IsNullOrEmpty(gridColumn.SortMemberPath))
                        {
                            propertyName = gridColumn.SortMemberPath;
                        }
                        // 3. Запасной вариант для ClipboardContentBinding
                        else if (gridColumn.ClipboardContentBinding is Binding clipBinding)
                        {
                            propertyName = clipBinding.Path.Path;
                        }

                        if (!string.IsNullOrEmpty(propertyName))
                        {
                            string headerText = gridColumn.Header?.ToString() ?? propertyName;

                            if (!mapping.ContainsKey(propertyName))
                            {
                                mapping.Add(propertyName, headerText);
                            }
                        }
                    }
                }
            }
            return mapping;
        }



    }
}
