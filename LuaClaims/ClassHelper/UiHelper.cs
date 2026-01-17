using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace LuaClaims.ClassHelper
{
    public static class UiHelper
    {
        /// <summary>
        /// Находит родительский элемент указанного типа в визуальном дереве WPF.
        /// </summary>
        /// <typeparam name="T">Тип родительского элемента, который нужно найти.</typeparam>
        /// <param name="current">Дочерний элемент, с которого начинается поиск.</param>
        /// <returns>Найденный родительский элемент или null, если он не найден.</returns>
        public static T FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            // Проходим вверх по дереву, пока не дойдем до самого верха (null)
            while (current != null)
            {
                // Проверяем, является ли текущий элемент тем типом, который мы ищем
                if (current is T)
                {
                    return (T)current;
                }

                // Если нет, переходим к следующему родителю
                current = VisualTreeHelper.GetParent(current);
            }

            return null;
        }
    }
}
