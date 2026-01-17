using Google.Api.Gax;
using LuaClaims.Model;
using LuaClaims.Model.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace LuaClaims.ClassHelper
{
    public class Mapers
    {



        #region Transliterate
        public static string[] TransliterateArray(string[] array)
        {
            return array.Select(Transliterate).ToArray();
        }
        public static string Transliterate(string input)
        {
            return new string(input.SelectMany(c => CyrillicToLatinMap.ContainsKey(c) ? CyrillicToLatinMap[c].ToCharArray() : new[] { c }).ToArray());
        }

        private static readonly Dictionary<char, string> CyrillicToLatinMap = new Dictionary<char, string>
    {
        {'А', "A"}, {'а', "a"},
        {'Б', "B"}, {'б', "b"},
        {'В', "B"}, {'в', "b"},
        {'Г', "G"}, {'г', "g"},
        {'Д', "D"}, {'д', "d"},
        {'Е', "E"}, {'е', "e"},
        {'Ё', "E"}, {'ё', "e"},
        {'Ж', "Zh"}, {'ж', "zh"},
        {'З', "Z"}, {'з', "z"},
        {'И', "I"}, {'и', "i"},
        {'Й', "Y"}, {'й', "y"},
        {'К', "K"}, {'к', "k"},
        {'Л', "L"}, {'л', "l"},
        {'М', "M"}, {'м', "m"},
        {'Н', "N"}, {'н', "n"},
        {'О', "O"}, {'о', "o"},
        {'П', "P"}, {'п', "p"},
        {'Р', "R"}, {'р', "r"},
        {'С', "C"}, {'с', "c"},
        {'Т', "T"}, {'т', "t"},
        {'У', "U"}, {'у', "u"},
        {'Ф', "F"}, {'ф', "f"},
        {'Х', "Kh"}, {'х', "kh"},
        {'Ц', "Ts"}, {'ц', "ts"},
        {'Ч', "Ch"}, {'ч', "ch"},
        {'Ш', "Sh"}, {'ш', "sh"},
        {'Щ', "Shch"}, {'щ', "shch"},
        {'Ъ', ""}, {'ъ', ""},
        {'Ы', "Y"}, {'ы', "y"},
        {'Ь', ""}, {'ь', ""},
        {'Э', "E"}, {'э', "e"},
        {'Ю', "Yu"}, {'ю', "yu"},
        {'Я', "Ya"}, {'я', "ya"}
    };

        #endregion

       // IEnumerable<Order> ----> ObservableCollection<OrderModel>
        public static ObservableCollection<OrderModel> MapEntityToObsrv(IEnumerable<Order> ordersFromDb)
        {
            ObservableCollection<OrderModel> _orderViewList = new ObservableCollection<OrderModel>();
            foreach (var item in ordersFromDb)
            {
                _orderViewList.Add(new OrderModel
                {
                    ID = item.ID,
                    OrderNumber = item.OrderNumber,
                    Article = item.Article,
                    ClaimReceivedDate = item.ClaimReceivedDate,
                    ClientReceivedOrderDateCalc = item.ClientReceivedOrderDateCalc,
                    DecisionSentLuaDate = item.DecisionSentLuaDate,
                    AdditionalInfoRequestDate = item.AdditionalInfoRequestDate,
                    ClaimSubmissionTermDays = item.ClaimSubmissionTermDays,
                    DecisionDeadlineLua = item.DecisionDeadlineLua,
                    IsKpiDone = item.IsKpiDone,
                    ActNumber = item.ActNumber,
                    ActDate = item.ActDate,
                    ShippingDate = item.ShippingDate,
                    ClientName = item.ClientName,
                    RecipientCity = item.RecipientCity,
                    ProductBarcode = item.ProductBarcode,
                    ProductType = item.ProductType,
                    Lot = item.Lot,
                    QtyInLorealDoc = item.QtyInLorealDoc,
                    QtyShippedReflex = item.QtyShippedReflex,
                    QtyInClaimPcs = item.QtyInClaimPcs,
                    ClaimType = item.ClaimType,
                    Pcb = item.Pcb,
                    MinShipments = item.MinShipments,
                    FullBoxesInClaim = item.FullBoxesInClaim,
                    PcsOutsideBox = item.PcsOutsideBox,
                    IsLabeling = item.IsLabeling,
                    IsBlist = item.IsBlist,
                    Division = item.Division,
                    ProductGroup = item.ProductGroup,
                    Comments = item.Comments,
                    HasDefectPhotos = item.HasDefectPhotos,
                    FMdecision = item.FMdecision,
                    ConfirmedQuantity = item.ConfirmedQuantity,
                    Responsibility = item.Responsibility,
                    ClaimResponseJustification = item.ClaimResponseJustification,
                    PostingDateSurplusShortage = item.PostingDateSurplusShortage,
                    ReturnOrWriteOff = item.ReturnOrWriteOff,
                    SurplusReturnReceivedDate = item.SurplusReturnReceivedDate,
                    QtySurplusAccepted = item.QtySurplusAccepted,
                    ProblemType = item.ProblemType,
                    Video = item.Video,
                    AnalysisResult = item.AnalysisResult,
                    GuiltyParty = item.GuiltyParty,
                    A13 = item.A13,
                    A62 = item.A62,
                    MissionNumber = item.MissionNumber,
                    CollectionMethod = item.CollectionMethod,
                    BaleaNumber = item.BaleaNumber,
                    PickingLocation = item.PickingLocation,
                    PickerLogin = item.PickerLogin,
                    //CollectionDate = item.CollectionDate,
                    //CollectionTime = item.CollectionTime,
                    AcemblyDateTime = item.AcemblyDateTime,
                    Taring = item.Taring,
                    BarcodeOverride = item.BarcodeOverride,
                    AntitrafficOverride = item.AntitrafficOverride,
                    Weight = item.Weight,
                    OrderCheckDate = item.OrderCheckDate,
                    Picking = item.Picking,
                    QtyPickingUnits = item.QtyPickingUnits,
                    WeightPerPcKg = item.WeightPerPcKg,
                    WeightPerPickingUnitKg = item.WeightPerPickingUnitKg,
                    TheoreticalLineWeightKg = item.TheoreticalLineWeightKg,
                    RealLineWeightKg = item.RealLineWeightKg,
                    WeightDiffRealTheorKg = item.WeightDiffRealTheorKg,
                    Tolerance = item.Tolerance,
                    ConsolidationDate = item.ConsolidationDate,
                    ShippingTime = item.ShippingTime,
                    ShippedBy = item.ShippedBy,
                    Ramp = item.Ramp,
                    ShippingMonth = item.ShippingMonth,
                    SurplusForReview = item.SurplusForReview,
                    ClaimReviewDate = item.ClaimReviewDate,
                    UpdateRecordDate = item.UpdateRecordDate,
                    State = OrderState.Unchanged ///<--------------------------------// ПОСЛЕ заполнения принудительно сбрасываем статус в Unchanged


                });

                
            }
            
            return _orderViewList;
        }



        // конвертация с ObservableCollection ---> DataTable для использования грида.
        public static DataTable ToDataTable(IEnumerable<OrderModel> orders)
        {
            DataTable table = new DataTable();

            // Создаем колонки на основе свойств OrderModel
            var properties = typeof(OrderModel).GetProperties();
            foreach (var prop in properties)
            {
                // Учитываем Nullable типы для корректной работы DataTable
                var propType = prop.PropertyType;
                if (propType.IsGenericType && propType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    propType = Nullable.GetUnderlyingType(propType);
                }
                table.Columns.Add(prop.Name, propType);
            }

            // Заполняем строки
            foreach (var item in orders)
            {
                var row = table.NewRow();
                foreach (var prop in properties)
                {
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }

            return table;
        }



        //dataTableRow > Order
        public static Order MapRowToEntity(DataRow row)
        {

        //    var wert = row.Table.Columns.Contains("QtyInClaimPcs") ? row.Field<double?>("QtyInClaimPcs") : null;
            string aaaa = string.Empty;
     
            return new Order
            {
                // Первичный ключ (мапим только для Update/Delete)
                //    ID = row.Table.Columns.Contains("ID") ? row.Field<int>("ID") : 0,

                // Строковые поля (String)
                OrderNumber = row.Field<string>("OrderNumber"),
                Article = row.Field<string>("Article"),
                ClaimSubmissionTermDays = row.Field<string>("ClaimSubmissionTermDays"),
                IsKpiDone = row.Field<string>("IsKpiDone"),
                ActNumber = row.Field<string>("ActNumber"),
                ClientName = row.Field<string>("ClientName"),
                RecipientCity = row.Field<string>("RecipientCity"),
                ProductBarcode = row.Field<string>("ProductBarcode"),
                ProductType = row.Field<string>("ProductType"),
                Lot = row.Field<string>("Lot"),
                QtyInLorealDoc = row.Field<string>("QtyInLorealDoc"),
                QtyShippedReflex = row.Field<string>("QtyShippedReflex"),
              
                ClaimType = row.Field<string>("ClaimType"),
           
                MinShipments = row.Field<string>("MinShipments"),
                
              
                IsLabeling = row.Field<string>("IsLabeling"),
                IsBlist = row.Field<string>("IsBlist"),
                Division = row.Field<string>("Division"),
                ProductGroup = row.Field<string>("ProductGroup"),
                Comments = row.Field<string>("Comments"),
                HasDefectPhotos = row.Field<string>("HasDefectPhotos"),
                FMdecision = row.Field<string>("FMdecision"),
                ConfirmedQuantity = row.Field<string>("ConfirmedQuantity"),
                Responsibility = row.Field<string>("Responsibility"),
                ClaimResponseJustification = row.Field<string>("ClaimResponseJustification"),
                ReturnOrWriteOff = row.Field<string>("ReturnOrWriteOff"),
                QtySurplusAccepted = row.Field<string>("QtySurplusAccepted"),
                ProblemType = row.Field<string>("ProblemType"),
                Video = row.Field<string>("Video"),
                AnalysisResult = row.Field<string>("AnalysisResult"),
                GuiltyParty = row.Field<string>("GuiltyParty"),
                A13 = row.Field<string>("A13"),
                A62 = row.Field<string>("A62"),
                MissionNumber = row.Field<string>("MissionNumber"),
                CollectionMethod = row.Field<string>("CollectionMethod"),
                BaleaNumber = row.Field<string>("BaleaNumber"),
                PickingLocation = row.Field<string>("PickingLocation"),
                PickerLogin = row.Field<string>("PickerLogin"),
                AcemblyDateTime = row.Field<string>("AcemblyDateTime"),
                Taring = row.Field<string>("Taring"),
                BarcodeOverride = row.Field<string>("BarcodeOverride"),
                AntitrafficOverride = row.Field<string>("AntitrafficOverride"),
                Weight = row.Field<string>("Weight"),
                Picking = row.Field<string>("Picking"),
                QtyPickingUnits = row.Field<string>("QtyPickingUnits"),
                WeightPerPcKg = row.Field<string>("WeightPerPcKg"),
                WeightPerPickingUnitKg = row.Field<string>("WeightPerPickingUnitKg"),
                TheoreticalLineWeightKg = row.Field<string>("TheoreticalLineWeightKg"),
                RealLineWeightKg = row.Field<string>("RealLineWeightKg"),
                WeightDiffRealTheorKg = row.Field<string>("WeightDiffRealTheorKg"),
                Tolerance = row.Field<string>("Tolerance"),
                ConsolidationDate = row.Field<string>("ConsolidationDate"),
                ShippingTime = row.Field<string>("ShippingTime"),
                ShippedBy = row.Field<string>("ShippedBy"),
                Ramp = row.Field<string>("Ramp"),
                SurplusForReview = row.Field<string>("SurplusForReview"),

                // Поля даты заменяем на ParseDate
                ClaimReceivedDate = ParseDate(row["ClaimReceivedDate"]),
                ClientReceivedOrderDateCalc = ParseDate(row["ClientReceivedOrderDateCalc"]),
                DecisionSentLuaDate = ParseDate(row["DecisionSentLuaDate"]),
                AdditionalInfoRequestDate = ParseDate(row["AdditionalInfoRequestDate"]),
                DecisionDeadlineLua = ParseDate(row["DecisionDeadlineLua"]),
                ActDate = ParseDate(row["ActDate"]),
                ShippingDate = ParseDate(row["ShippingDate"]),
                PostingDateSurplusShortage = ParseDate(row["PostingDateSurplusShortage"]),
                SurplusReturnReceivedDate = ParseDate(row["SurplusReturnReceivedDate"]),
                OrderCheckDate = ParseDate(row["OrderCheckDate"]),
                ClaimReviewDate = ParseDate(row["ClaimReviewDate"]),

                // Целочисленные поля (int?)
                //ShippingMonth = row.Field<int?>("ShippingMonth")
                //ShippingMonth = int.TryParse(row["ShippingMonth"]?.ToString(), out int m) ? m : (int?)null,  //Мiсяць_вiдвантаження 
                //FullBoxesInClaim = int.TryParse(row["FullBoxesInClaim"]?.ToString(), out int fbc) ? fbc : (int?)null, //Коробiв_в_рекламацiї_повних 
                //PcsOutsideBox = int.TryParse(row["PcsOutsideBox"]?.ToString(), out int pob) ? pob : (int?)null, //// Штук_по_за_короба
                //                                                                                                // Целочисленные поля (int?)
                ShippingMonth = row.Table.Columns.Contains("ShippingMonth") ? row.Field<int?>("ShippingMonth") : null,
                FullBoxesInClaim = row.Table.Columns.Contains("FullBoxesInClaim") ? row.Field<int?>("FullBoxesInClaim") : null,
                PcsOutsideBox = row.Table.Columns.Contains("PcsOutsideBox") ? row.Field<int?>("PcsOutsideBox") : null,


                //double?
                //QtyInClaimPcs = double.TryParse(row["QtyInClaimPcs"]?.ToString(), out double q) ? q : (double?)null, // Кiл_ть_в_рекламацiї_шт
                //Pcb = double.TryParse(row["Pcb"]?.ToString(), out double p) ? p : (double?)null,    //PCB
                QtyInClaimPcs = row.Table.Columns.Contains("QtyInClaimPcs") ? row.Field<double?>("QtyInClaimPcs") : null,
                Pcb = row.Table.Columns.Contains("Pcb") ? row.Field<double?>("Pcb") : null

            };
        }




        private static DateTime? ParseDate(object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            if (DateTime.TryParse(value.ToString(), out DateTime result))
                return result;

            return null;
        }





        //обновление
        public static void UpdateEntityFromRow(Order entity, DataRow row)
        {
            // Строковые поля
            entity.OrderNumber = row.Field<string>("OrderNumber");
            entity.Article = row.Field<string>("Article");
            entity.ClaimSubmissionTermDays = row.Field<string>("ClaimSubmissionTermDays");
            entity.IsKpiDone = row.Field<string>("IsKpiDone");
            entity.ActNumber = row.Field<string>("ActNumber");
            entity.ClientName = row.Field<string>("ClientName");
            entity.RecipientCity = row.Field<string>("RecipientCity");
            entity.ProductBarcode = row.Field<string>("ProductBarcode");
            entity.ProductType = row.Field<string>("ProductType");
            entity.Lot = row.Field<string>("Lot");
            entity.QtyInLorealDoc = row.Field<string>("QtyInLorealDoc");
            entity.QtyShippedReflex = row.Field<string>("QtyShippedReflex");
            entity.QtyInClaimPcs = row.Field<double>("QtyInClaimPcs");
            entity.ClaimType = row.Field<string>("ClaimType");
            entity.Pcb = row.Field<double>("Pcb");
            entity.MinShipments = row.Field<string>("MinShipments");
            entity.FullBoxesInClaim = row.Field<int>("FullBoxesInClaim");
            entity.PcsOutsideBox = row.Field<int>("PcsOutsideBox");
            entity.IsLabeling = row.Field<string>("IsLabeling");
            entity.IsBlist = row.Field<string>("IsBlist");
            entity.Division = row.Field<string>("Division");
            entity.ProductGroup = row.Field<string>("ProductGroup");
            entity.Comments = row.Field<string>("Comments");
            entity.HasDefectPhotos = row.Field<string>("HasDefectPhotos");
            entity.FMdecision = row.Field<string>("FMdecision");
            entity.ConfirmedQuantity = row.Field<string>("ConfirmedQuantity");
            entity.Responsibility = row.Field<string>("Responsibility");
            entity.ClaimResponseJustification = row.Field<string>("ClaimResponseJustification");
            entity.ReturnOrWriteOff = row.Field<string>("ReturnOrWriteOff");
            entity.QtySurplusAccepted = row.Field<string>("QtySurplusAccepted");
            entity.ProblemType = row.Field<string>("ProblemType");
            entity.Video = row.Field<string>("Video");
            entity.AnalysisResult = row.Field<string>("AnalysisResult");
            entity.GuiltyParty = row.Field<string>("GuiltyParty");
            entity.A13 = row.Field<string>("A13");
            entity.A62 = row.Field<string>("A62");
            entity.MissionNumber = row.Field<string>("MissionNumber");
            entity.CollectionMethod = row.Field<string>("CollectionMethod");
            entity.BaleaNumber = row.Field<string>("BaleaNumber");
            entity.PickingLocation = row.Field<string>("PickingLocation");
            entity.PickerLogin = row.Field<string>("PickerLogin");
            entity.AcemblyDateTime = row.Field<string>("AcemblyDateTime");
            entity.Taring = row.Field<string>("Taring");
            entity.BarcodeOverride = row.Field<string>("BarcodeOverride");
            entity.AntitrafficOverride = row.Field<string>("AntitrafficOverride");
            entity.Weight = row.Field<string>("Weight");
            entity.Picking = row.Field<string>("Picking");
            entity.QtyPickingUnits = row.Field<string>("QtyPickingUnits");
            entity.WeightPerPcKg = row.Field<string>("WeightPerPcKg");
            entity.WeightPerPickingUnitKg = row.Field<string>("WeightPerPickingUnitKg");
            entity.TheoreticalLineWeightKg = row.Field<string>("TheoreticalLineWeightKg");
            entity.RealLineWeightKg = row.Field<string>("RealLineWeightKg");
            entity.WeightDiffRealTheorKg = row.Field<string>("WeightDiffRealTheorKg");
            entity.Tolerance = row.Field<string>("Tolerance");
            entity.ConsolidationDate = row.Field<string>("ConsolidationDate");
            entity.ShippingTime = row.Field<string>("ShippingTime");
            entity.ShippedBy = row.Field<string>("ShippedBy");
            entity.Ramp = row.Field<string>("Ramp");
            entity.SurplusForReview = row.Field<string>("SurplusForReview");

            // Поля даты (DateTime?)
            entity.ClaimReceivedDate = row.Field<DateTime?>("ClaimReceivedDate");
            entity.ClientReceivedOrderDateCalc = row.Field<DateTime?>("ClientReceivedOrderDateCalc");
            entity.DecisionSentLuaDate = row.Field<DateTime?>("DecisionSentLuaDate");
            entity.AdditionalInfoRequestDate = row.Field<DateTime?>("AdditionalInfoRequestDate");
            entity.DecisionDeadlineLua = row.Field<DateTime?>("DecisionDeadlineLua");
            entity.ActDate = row.Field<DateTime?>("ActDate");
            entity.ShippingDate = row.Field<DateTime?>("ShippingDate");
            entity.PostingDateSurplusShortage = row.Field<DateTime?>("PostingDateSurplusShortage");
            entity.SurplusReturnReceivedDate = row.Field<DateTime?>("SurplusReturnReceivedDate");
            entity.OrderCheckDate = row.Field<DateTime?>("OrderCheckDate");
            entity.ClaimReviewDate = row.Field<DateTime?>("ClaimReviewDate");

            // Числовые поля
            entity.ShippingMonth = row.Field<int?>("ShippingMonth");
        }



        //mapping for dataGridBigQuery
        public static Dictionary<string, string> GetResourceHeaders()
        {
            var mapping = new Dictionary<string, string>();

            if (Application.Current.TryFindResource("mssqlGrig") is Array resourceColumns)
            {
                foreach (var col in resourceColumns)
                {
                    string propertyName = string.Empty;
                    string headerText = (col as DataGridColumn)?.Header?.ToString() ?? string.Empty;

                    // Вариант 1: Обычные текстовые колонки
                    if (col is DataGridBoundColumn boundCol && boundCol.Binding is Binding binding)
                    {
                        propertyName = binding.Path.Path;
                    }
                    // Вариант 2: Шаблонные колонки (DatePicker и т.д.)
                    else if (col is DataGridTemplateColumn templateCol)
                    {
                        // Используем SortMemberPath как ключ маппинга
                        propertyName = templateCol.SortMemberPath;
                    }

                    if (!string.IsNullOrEmpty(propertyName) && !mapping.ContainsKey(propertyName))
                    {
                        mapping.Add(propertyName, headerText);
                    }
                }
            }
            return mapping;
        }


        public static DataTable CreateEmptyTableFromResources()
        {

            DataTable dt = new DataTable();
            var resourceHeaders = Mapers.GetResourceHeaders();

            foreach (var entry in resourceHeaders)
            {
                // Добавляем колонку, используя PropertyName из ресурсов как имя колонки
                // По умолчанию ставим тип string, при поиске он уточнит типы
                dt.Columns.Add(entry.Key, typeof(string));
            }
            return dt;
        }




        public static Order OrderModelToOrder(OrderModel model)
        {
            if (model == null) return null;

            return new Order
            {
                // Первичный ключ — критически важен для Update и Delete
                ID = model.ID,

                // Строковые поля
                OrderNumber = model.OrderNumber,
                Article = model.Article,
                ClaimSubmissionTermDays = model.ClaimSubmissionTermDays,
                IsKpiDone = model.IsKpiDone,
                ActNumber = model.ActNumber,
                ClientName = model.ClientName,
                RecipientCity = model.RecipientCity,
                ProductBarcode = model.ProductBarcode,
                ProductType = model.ProductType,
                Lot = model.Lot,
                QtyInLorealDoc = model.QtyInLorealDoc,
                QtyShippedReflex = model.QtyShippedReflex,
                ClaimType = model.ClaimType,
                Pcb = model.Pcb, // double?
                MinShipments = model.MinShipments,
                FullBoxesInClaim = model.FullBoxesInClaim, // int?
                PcsOutsideBox = model.PcsOutsideBox, // int?
                IsLabeling = model.IsLabeling,
                IsBlist = model.IsBlist,
                Division = model.Division,
                ProductGroup = model.ProductGroup,
                Comments = model.Comments,
                HasDefectPhotos = model.HasDefectPhotos,
                FMdecision = model.FMdecision,
                ConfirmedQuantity = model.ConfirmedQuantity,
                Responsibility = model.Responsibility,
                ClaimResponseJustification = model.ClaimResponseJustification,
                ReturnOrWriteOff = model.ReturnOrWriteOff,
                QtySurplusAccepted = model.QtySurplusAccepted,
                ProblemType = model.ProblemType,
                Video = model.Video,
                AnalysisResult = model.AnalysisResult,
                GuiltyParty = model.GuiltyParty,
                A13 = model.A13,
                A62 = model.A62,
                MissionNumber = model.MissionNumber,
                CollectionMethod = model.CollectionMethod,
                BaleaNumber = model.BaleaNumber,
                PickingLocation = model.PickingLocation,
                PickerLogin = model.PickerLogin,
                AcemblyDateTime = model.AcemblyDateTime,
                Taring = model.Taring,
                BarcodeOverride = model.BarcodeOverride,
                AntitrafficOverride = model.AntitrafficOverride,
                Weight = model.Weight,
                Picking = model.Picking,
                QtyPickingUnits = model.QtyPickingUnits,
                WeightPerPcKg = model.WeightPerPcKg,
                WeightPerPickingUnitKg = model.WeightPerPickingUnitKg,
                TheoreticalLineWeightKg = model.TheoreticalLineWeightKg,
                RealLineWeightKg = model.RealLineWeightKg,
                WeightDiffRealTheorKg = model.WeightDiffRealTheorKg,
                Tolerance = model.Tolerance,
                ConsolidationDate = model.ConsolidationDate,
                ShippingTime = model.ShippingTime,
                ShippedBy = model.ShippedBy,
                Ramp = model.Ramp,
                SurplusForReview = model.SurplusForReview,

                // Поля дат (DateTime?)
                ClaimReceivedDate = model.ClaimReceivedDate,
                ClientReceivedOrderDateCalc = model.ClientReceivedOrderDateCalc,
                DecisionSentLuaDate = model.DecisionSentLuaDate,
                AdditionalInfoRequestDate = model.AdditionalInfoRequestDate,
                DecisionDeadlineLua = model.DecisionDeadlineLua,
                ActDate = model.ActDate,
                ShippingDate = model.ShippingDate,
                PostingDateSurplusShortage = model.PostingDateSurplusShortage,
                SurplusReturnReceivedDate = model.SurplusReturnReceivedDate,
                OrderCheckDate = model.OrderCheckDate,
                ClaimReviewDate = model.ClaimReviewDate,
                UpdateRecordDate = model.UpdateRecordDate,
                

                // Числовые поля
                ShippingMonth = model.ShippingMonth,
                QtyInClaimPcs = model.QtyInClaimPcs // double?
            };
        }






        public static OrderModel MapRowToOrderModel(DataRow row)
        {
            if (row == null) return null;

            return new OrderModel
            {
                // Первичный ключ (для BigQuery обычно 0)
                //ID = row.Table.Columns.Contains("ID") && row["ID"] != DBNull.Value
                //     ? Convert.ToInt32(row["ID"])
                //     : 0,

                // Строковые поля (используем безопасное приведение)
                OrderNumber = row.Table.Columns.Contains("OrderNumber") ? row["OrderNumber"]?.ToString() : null,
                Article = row.Table.Columns.Contains("Article") ? row["Article"]?.ToString() : null,
                ClaimSubmissionTermDays = row.Table.Columns.Contains("ClaimSubmissionTermDays") ? row["ClaimSubmissionTermDays"]?.ToString() : null,
                IsKpiDone = row.Table.Columns.Contains("IsKpiDone") ? row["IsKpiDone"]?.ToString() : null,
                ActNumber = row.Table.Columns.Contains("ActNumber") ? row["ActNumber"]?.ToString() : null,
                ClientName = row.Table.Columns.Contains("ClientName") ? row["ClientName"]?.ToString() : null,
                RecipientCity = row.Table.Columns.Contains("RecipientCity") ? row["RecipientCity"]?.ToString() : null,
                ProductBarcode = row.Table.Columns.Contains("ProductBarcode") ? row["ProductBarcode"]?.ToString() : null,
                ProductType = row.Table.Columns.Contains("ProductType") ? row["ProductType"]?.ToString() : null,
                Lot = row.Table.Columns.Contains("Lot") ? row["Lot"]?.ToString() : null,
                QtyInLorealDoc = row.Table.Columns.Contains("QtyInLorealDoc") ? row["QtyInLorealDoc"]?.ToString() : null,
                QtyShippedReflex = row.Table.Columns.Contains("QtyShippedReflex") ? row["QtyShippedReflex"]?.ToString() : null,
                ClaimType = row.Table.Columns.Contains("ClaimType") ? row["ClaimType"]?.ToString() : null,
                MinShipments = row.Table.Columns.Contains("MinShipments") ? row["MinShipments"]?.ToString() : null,
                IsLabeling = row.Table.Columns.Contains("IsLabeling") ? row["IsLabeling"]?.ToString() : null,
                IsBlist = row.Table.Columns.Contains("IsBlist") ? row["IsBlist"]?.ToString() : null,
                Division = row.Table.Columns.Contains("Division") ? row["Division"]?.ToString() : null,
                ProductGroup = row.Table.Columns.Contains("ProductGroup") ? row["ProductGroup"]?.ToString() : null,
                Comments = row.Table.Columns.Contains("Comments") ? row["Comments"]?.ToString() : null,
                HasDefectPhotos = row.Table.Columns.Contains("HasDefectPhotos") ? row["HasDefectPhotos"]?.ToString() : null,
                FMdecision = row.Table.Columns.Contains("FMdecision") ? row["FMdecision"]?.ToString() : null,
                ConfirmedQuantity = row.Table.Columns.Contains("ConfirmedQuantity") ? row["ConfirmedQuantity"]?.ToString() : null,
                Responsibility = row.Table.Columns.Contains("Responsibility") ? row["Responsibility"]?.ToString() : null,
                ClaimResponseJustification = row.Table.Columns.Contains("ClaimResponseJustification") ? row["ClaimResponseJustification"]?.ToString() : null,
                ReturnOrWriteOff = row.Table.Columns.Contains("ReturnOrWriteOff") ? row["ReturnOrWriteOff"]?.ToString() : null,
                QtySurplusAccepted = row.Table.Columns.Contains("QtySurplusAccepted") ? row["QtySurplusAccepted"]?.ToString() : null,
                ProblemType = row.Table.Columns.Contains("ProblemType") ? row["ProblemType"]?.ToString() : null,
                Video = row.Table.Columns.Contains("Video") ? row["Video"]?.ToString() : null,
                AnalysisResult = row.Table.Columns.Contains("AnalysisResult") ? row["AnalysisResult"]?.ToString() : null,
                GuiltyParty = row.Table.Columns.Contains("GuiltyParty") ? row["GuiltyParty"]?.ToString() : null,
                A13 = row.Table.Columns.Contains("A13") ? row["A13"]?.ToString() : null,
                A62 = row.Table.Columns.Contains("A62") ? row["A62"]?.ToString() : null,
                MissionNumber = row.Table.Columns.Contains("MissionNumber") ? row["MissionNumber"]?.ToString() : null,
                CollectionMethod = row.Table.Columns.Contains("CollectionMethod") ? row["CollectionMethod"]?.ToString() : null,
                BaleaNumber = row.Table.Columns.Contains("BaleaNumber") ? row["BaleaNumber"]?.ToString() : null,
                PickingLocation = row.Table.Columns.Contains("PickingLocation") ? row["PickingLocation"]?.ToString() : null,
                PickerLogin = row.Table.Columns.Contains("PickerLogin") ? row["PickerLogin"]?.ToString() : null,
                AcemblyDateTime = row.Table.Columns.Contains("AcemblyDateTime") ? row["AcemblyDateTime"]?.ToString() : null,
                Taring = row.Table.Columns.Contains("Taring") ? row["Taring"]?.ToString() : null,
                BarcodeOverride = row.Table.Columns.Contains("BarcodeOverride") ? row["BarcodeOverride"]?.ToString() : null,
                AntitrafficOverride = row.Table.Columns.Contains("AntitrafficOverride") ? row["AntitrafficOverride"]?.ToString() : null,
                Weight = row.Table.Columns.Contains("Weight") ? row["Weight"]?.ToString() : null,
                Picking = row.Table.Columns.Contains("Picking") ? row["Picking"]?.ToString() : null,
                QtyPickingUnits = row.Table.Columns.Contains("QtyPickingUnits") ? row["QtyPickingUnits"]?.ToString() : null,
                WeightPerPcKg = row.Table.Columns.Contains("WeightPerPcKg") ? row["WeightPerPcKg"]?.ToString() : null,
                WeightPerPickingUnitKg = row.Table.Columns.Contains("WeightPerPickingUnitKg") ? row["WeightPerPickingUnitKg"]?.ToString() : null,
                TheoreticalLineWeightKg = row.Table.Columns.Contains("TheoreticalLineWeightKg") ? row["TheoreticalLineWeightKg"]?.ToString() : null,
                RealLineWeightKg = row.Table.Columns.Contains("RealLineWeightKg") ? row["RealLineWeightKg"]?.ToString() : null,
                WeightDiffRealTheorKg = row.Table.Columns.Contains("WeightDiffRealTheorKg") ? row["WeightDiffRealTheorKg"]?.ToString() : null,
                Tolerance = row.Table.Columns.Contains("Tolerance") ? row["Tolerance"]?.ToString() : null,
                ConsolidationDate = row.Table.Columns.Contains("ConsolidationDate") ? row["ConsolidationDate"]?.ToString() : null,
                ShippingTime = row.Table.Columns.Contains("ShippingTime") ? row["ShippingTime"]?.ToString() : null,
                ShippedBy = row.Table.Columns.Contains("ShippedBy") ? row["ShippedBy"]?.ToString() : null,
                Ramp = row.Table.Columns.Contains("Ramp") ? row["Ramp"]?.ToString() : null,
                SurplusForReview = row.Table.Columns.Contains("SurplusForReview") ? row["SurplusForReview"]?.ToString() : null,

                // Поля дат (используем ваш статический метод ParseDate)
                ClaimReceivedDate = ParseDate(row["ClaimReceivedDate"]),
                ClientReceivedOrderDateCalc = ParseDate(row["ClientReceivedOrderDateCalc"]),
                DecisionSentLuaDate = ParseDate(row["DecisionSentLuaDate"]),
                AdditionalInfoRequestDate = ParseDate(row["AdditionalInfoRequestDate"]),
                DecisionDeadlineLua = ParseDate(row["DecisionDeadlineLua"]),
                ActDate = ParseDate(row["ActDate"]),
                ShippingDate = ParseDate(row["ShippingDate"]),
                PostingDateSurplusShortage = ParseDate(row["PostingDateSurplusShortage"]),
                SurplusReturnReceivedDate = ParseDate(row["SurplusReturnReceivedDate"]),
                OrderCheckDate = ParseDate(row["OrderCheckDate"]),
                ClaimReviewDate = ParseDate(row["ClaimReviewDate"]),

                // Числовые поля (используем ваши безопасные методы ParseDouble и ParseInt)
                QtyInClaimPcs = ParseDouble(row["QtyInClaimPcs"]),
                Pcb = ParseDouble(row["Pcb"]),
                ShippingMonth = ParseInt(row["ShippingMonth"]),
                FullBoxesInClaim = ParseInt(row["FullBoxesInClaim"]),
                PcsOutsideBox = ParseInt(row["PcsOutsideBox"]),

                // Состояние
                State = OrderState.Unchanged
            };
        }





        private static double? ParseDouble(object value)
        {
            // 1. Проверяем на null, DBNull или пустую строку
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            // 2. Если это уже число
            if (value is double d) return d;
            if (value is float f) return (double)f;
            if (value is decimal dc) return (double)dc;

            // 3. Безопасный парсинг строки
            string str = value.ToString().Replace(',', '.').Trim();
            if (double.TryParse(str, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            return null;
        }

        private static int? ParseInt(object value)
        {
            // 1. Проверяем на null, DBNull или пустую строку
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString()))
                return null;

            // 2. Если это уже int
            if (value is int i) return i;
            if (value is long l) return (int)l;

            // 3. Безопасный парсинг строки
            if (int.TryParse(value.ToString().Trim(), out int result))
            {
                return result;
            }

            return null;
        }


        ////-----------------------------------------------------------------Column Tamplate-------------------------------------------------
        ///

        // Превращаем список в строку (для записи в БД)
        public static string ColumnsToString(List<string> columns)
        {
            if (columns == null || !columns.Any()) return "[]";
            return JsonSerializer.Serialize(columns);
        }

        // Превращаем строку из БД обратно в список
        public static List<string> StringToColumns(string columnsJson)
        {
            if (string.IsNullOrWhiteSpace(columnsJson)) return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(columnsJson) ?? new List<string>();
            }
            catch
            {
                return new List<string>();
            }
        }





    }
}
