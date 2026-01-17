using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuaClaims.Model
{
    public class OrderModelHelper
    {
        // Метод, который переводит объект в состояние "Изменен"
        public static OrderState MarkAsModified(OrderState State)
        {
            // Если объект новый, он должен оставаться в статусе Added для BulkInsert
            if (State == OrderState.Unchanged)
            {
               return State = OrderState.Modified;
            }
            return State;
        }


        //МЕТОД: Расчет коробок
        public static (int? FullBoxes, int? OutsideBox) CalculateBoxes(double? qty, double? pcb)
        {
            // 1. Если количество пустое или 0
            if (!qty.HasValue || qty.Value == 0)
            {
                return (null, null);
            }

            // 2. Если PCB пустое или некорректное (0 или меньше)
            if (!pcb.HasValue || pcb.Value <= 0)
            {
                // Все количество идет "вне коробок", округляем вниз для безопасности
                return (null, (int?)Math.Floor(qty.Value));
            }

            try
            {
                // 3. Основной расчет
                int fullBoxes = (int)Math.Floor(qty.Value / pcb.Value);
                // Используем Round для остатка, чтобы избежать проблем точности double (например, 0.999999)
                int remainder = (int)Math.Round(qty.Value % pcb.Value);

                return (fullBoxes > 0 ? fullBoxes : null,
                        remainder > 0 ? remainder : null);
            }
            catch
            {
                return (null, null);
            }
        }

        //метод вичисления Кпі
        public static string UpdateKpiStatus(string? IsKpiDone, DateTime? _decisionDeadlineLua, DateTime? _decisionSentLuaDate)
        {
            if (_decisionDeadlineLua == null || _decisionSentLuaDate == null)
            {
              return  IsKpiDone = string.Empty;
            }
            else
            {
                // Сравниваем даты без учета времени (Date)
                if (_decisionDeadlineLua.Value.Date >= _decisionSentLuaDate.Value.Date)
                {
                 return   IsKpiDone = "Так";
                }
                else
                {
                 return   IsKpiDone = "Ні";
                }
            }
        }

        public static DateTime? UpdateClientReceivedOrderDate(DateTime? ShippingDate, string? RecipientCity)
        {
            if (!ShippingDate.HasValue)
            {


                return null;
            }

            DateTime date = ShippingDate.Value;
            // Приводимо до нижнього регістру для надійного порівняння
            string city = (RecipientCity ?? string.Empty).ToLower().Trim();

            // Перевіряємо, чи містить рядок назву міста
            bool isFastCity = city.Contains("київ") ||
                              city.Contains("бориспіль") ||
                              city.Contains("бровари") ||
                              string.IsNullOrEmpty(city);

            if (isFastCity)
            {
                // Якщо Київ або передмістя — дата не змінюється
               return date;
            }
            else
            {
                // Якщо п'ятниця — додаємо 3 дні, інакше 1 день
                if (date.DayOfWeek == DayOfWeek.Friday)
                {
                    return date.AddDays(3);
                }
                else
                {
                   return date.AddDays(1);
                }
            }
        }

    }
}
