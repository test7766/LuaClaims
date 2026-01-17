using LuaClaims.Data.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuaClaims.Model.DataModel
{
   public class Order : IEntity
    {
        
        [Key]
        public int ID { get; set; }
        public string? OrderNumber { get; set; } // Номер_замовлення
        public string? Article { get; set; } // Артикул
        public DateTime? ClaimReceivedDate { get; set; } // Дата_отримання_рекламацiї
        public DateTime? ClientReceivedOrderDateCalc { get; set; } // Дата_отримання_замовлення_клiєнтом_розрахунок
        public DateTime? DecisionSentLuaDate { get; set; } // Дата_рiшення_вiдправлено_LUA
        public DateTime? AdditionalInfoRequestDate { get; set; } // Дата_запиту_додаткової_iнформацiї
        public string? ClaimSubmissionTermDays { get; set; } // Термiн_подання_рекламацiї_днi
        public DateTime? DecisionDeadlineLua { get; set; } // Крайнiй_термiн_вiдправки_рiшення_LUA_2_3_роб_днi
        public string? IsKpiDone { get; set; } // KPI_виконано_да_нi
        public string? ActNumber { get; set; } // номер_акту
        public DateTime? ActDate { get; set; } // дата_акту
        public DateTime? ShippingDate { get; set; } // Дата_вiдвантаження
        public string? ClientName { get; set; } // Клiєнт_назва
        public string? RecipientCity { get; set; } // Мiсто_отримувача
        public string? ProductBarcode { get; set; } // Штрих_код_товару
        public string? ProductType { get; set; } // Тип_товару
        public string? Lot { get; set; } // ЛОТ
        public string? QtyInLorealDoc { get; set; } // Кiл_ть_в_док_Лореаль
        public string? QtyShippedReflex { get; set; } // Кiл_ть_вiдвантажено_Рефлекс
        public double? QtyInClaimPcs { get; set; } // Кiл_ть_в_рекламацiї_шт
        public string? ClaimType { get; set; } // ТИП_рекламацiї
        public double? Pcb { get; set; } // PCB
        public string? MinShipments { get; set; } // Мiнiмум_вiдвантажень
        public int? FullBoxesInClaim { get; set; } // Коробiв_в_рекламацiї_повних
        public int? PcsOutsideBox { get; set; } // Штук_по_за_короба
        public string? IsLabeling { get; set; } // Лейбування_да_нi
        public string? IsBlist { get; set; } // Блист_да_нi
        public string? Division { get; set; } // Дiивзiон
        public string? ProductGroup { get; set; } // Група_продукцiї
        public string? Comments { get; set; } // Коментарi
        public string? HasDefectPhotos { get; set; } // Наявнiсть_фото_по_браку
        public string? FMdecision { get; set; } // Рiшення_FM

        public string? ConfirmedQuantity { get; set; } // Пiдтверджена_кiлькiсть
        public string? Responsibility { get; set; } // Вiдповiдальнiсть
        public string? ClaimResponseJustification { get; set; } // Обгрунтування_вiдповiдi_на_рекламацiю
        public DateTime? PostingDateSurplusShortage { get; set; } // Дата_проводки_для_пiдтверджених_надлишкiв_нестач
        public string? ReturnOrWriteOff { get; set; } // Повернення_або_Списання_для_надлишкiв_нестач
        public DateTime? SurplusReturnReceivedDate { get; set; } // Дата_отримання_повернення_надлишкiв
        public string? QtySurplusAccepted { get; set; } // Кiл_ть_надлишкiв_прийнято
        public string? ProblemType { get; set; } // Тип_проблеми
        public string? Video { get; set; } // Вiдео
        public string? AnalysisResult { get; set; } // Результат_аналiзу
        public string? GuiltyParty { get; set; } // Винний
        public string? A13 { get; set; } // A13
        public string? A62 { get; set; } // A62
        public string? MissionNumber { get; set; } // Номер_мисiї
        public string? CollectionMethod { get; set; } // Як_збирався
        public string? BaleaNumber { get; set; } // Номер_Балеа
        public string? PickingLocation { get; set; } // Miсце_вiдбору
        public string? PickerLogin { get; set; } // Логiн_збиральника
        //public string? CollectionDate { get; set; } // Дата_зборки
        //public string? CollectionTime { get; set; } // Час_зборки
        public string? AcemblyDateTime { get; set; } // --дата та час сборки
        public string? Taring { get; set; } // Тарирование
        public string? BarcodeOverride { get; set; } // Barcode_Override
        public string? AntitrafficOverride { get; set; } // Antitraffic_override
        public string? Weight { get; set; } // Вага
        public DateTime? OrderCheckDate { get; set; } // Дата_перевiрки_замовлення
        public string? Picking { get; set; } // Вiдбiр
        public string? QtyPickingUnits { get; set; } // Кiл_ть_одиницi_вiдбору
        public string? WeightPerPcKg { get; set; } // Вага_1шт_кг
        public string? WeightPerPickingUnitKg { get; set; } // Вага_одиницi_вiдбору_кг
        public string? TheoreticalLineWeightKg { get; set; } // Теоретична_вага_лiнiї_кг
        public string? RealLineWeightKg { get; set; } // Реальна_вага_лiнiї_кг
        public string? WeightDiffRealTheorKg { get; set; } // Рiзн_у_вазi_кг_реал_теор
        public string? Tolerance { get; set; } // Толерантнiсть
        public string? ConsolidationDate { get; set; } // Дата_консолiдацiї
        public string? ShippingTime { get; set; } // Час_вiдвантаження
        public string? ShippedBy { get; set; } // Хто_вiдвантажував
        public string? Ramp { get; set; } // Рампа
        public int? ShippingMonth { get; set; } // Мiсяць_вiдвантаження
        public string? SurplusForReview { get; set; } // Надлишки_для_перегляду_рекламацiй_по_нестачам
        public DateTime? ClaimReviewDate { get; set; } // Дата_перегляду_рекламацiї
        public DateTime? UpdateRecordDate { get; set; } // Дата оновлення данних

    }
}
