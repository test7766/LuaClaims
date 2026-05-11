using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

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


        //-------------------------------метод вичисления Кпі------------Формула1--------------------
        public static string UpdateKpiStatus(string? IsKpiDone, DateTime? _decisionDeadlineLua, DateTime? _decisionSentLuaDate)
        {
            if (_decisionDeadlineLua == null || _decisionSentLuaDate == null)
            {
                return IsKpiDone = string.Empty;
            }
            else
            {
                // Сравниваем даты без учета времени (Date)
                if (_decisionDeadlineLua.Value.Date >= _decisionSentLuaDate.Value.Date)
                {
                    return IsKpiDone = "Так";
                }
                else
                {
                    return IsKpiDone = "Ні";
                }
            }
        }


        //------------Формула2----------місяць відвантаження----------

        /// ------------------------МЕТОД: Расчет коробок---------------------Формула3---------------------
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





        //-----------------------Формула4----города дні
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



        //public static DateTime? AddWorkDay(DateTime? _decisionSentLuaDate)
        //{

        //    if (_decisionSentLuaDate != null) 
        //    {
        //        DateTime date1 = _decisionSentLuaDate.Value;


        //        // Якщо п'ятниця — додаємо 3 дні, інакше 1 день
        //        if (date1.DayOfWeek == DayOfWeek.Friday)
        //        {
        //            return date1.AddDays(3);
        //        }
        //        else
        //        {
        //            return date1.AddDays(1);
        //        }

        //    }
        //    else
        //    {
        //        return _decisionSentLuaDate;
        //    }

        //}




        public static DateTime? AddWorkDays(DateTime? _decisionSentLuaDate, int daysToAdd = 3)
        {
            if (_decisionSentLuaDate == null) return null;

            DateTime resultDate = _decisionSentLuaDate.Value;
            int addedDays = 0;

            while (addedDays < daysToAdd)
            {
                // Добавляем 1 календарный день
                resultDate = resultDate.AddDays(1);

                // Если это не суббота и не воскресенье — засчитываем как рабочий день
                if (resultDate.DayOfWeek != DayOfWeek.Saturday && resultDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    addedDays++;
                }
            }

            return resultDate;
        }


    }
}
