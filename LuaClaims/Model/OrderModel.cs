using Microsoft.IdentityModel.Tokens;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LuaClaims.Model
{
    public enum OrderState { Unchanged, Added, Modified, Deleted }
    public class OrderModel :  INotifyPropertyChanged
    {
        //свойства модификации данных
        private OrderState _state = OrderState.Unchanged;
        public OrderState State
        {
            get => _state;
            set { _state = value; OnPropertyChanged(); }
        }

        //id
        private int _id;
        public int ID
        {
            get => _id;
            set
            {
                _id = value; OnPropertyChanged();
            }
        }

        //_номер_замовлення
        private string? _orderNumber;
        public string? OrderNumber
        {
            get => _orderNumber;
            set {
                if (_orderNumber != value)
                {
                    _orderNumber = value;
                   State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }

        //Артикул
        private string? _article;
        public string? Article
        {
            get => _article;
            set
            {
                if (_article != value)
                {
                    _article = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }

        //Дата_отримання_рекламацiї
        private DateTime? _claimReceivedDate;
        public DateTime? ClaimReceivedDate
        {
            get => _claimReceivedDate;
            set
            {
                if (_claimReceivedDate != value)
                {
                    _claimReceivedDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    DecisionDeadlineLua = OrderModelHelper.AddWorkDays(_claimReceivedDate);
                    UpdateClaimSubmissionTerm();
                    OnPropertyChanged();
                }
            }
        }

        private void UpdateClaimSubmissionTerm()
        {
            if (ClaimReceivedDate.HasValue && ClientReceivedOrderDateCalc.HasValue)
            {
                // Вычисляем разницу в днях (аналог Дата1 - Дата2 в Excel)
                TimeSpan diff = ClaimReceivedDate.Value - ClientReceivedOrderDateCalc.Value;
                ClaimSubmissionTermDays =  diff.Days.ToString();

            }
            else
            {
                // Аналог "" в Excel при ошибке или пустых данных
                ClaimSubmissionTermDays = string.Empty;
            }
        }
        //Дата_отримання_замовлення_клiєнтом_розрахунок
        private DateTime? _clientReceivedOrderDateCalc;
        public DateTime? ClientReceivedOrderDateCalc
        {
            get => _clientReceivedOrderDateCalc;
            set
            {
                if (_clientReceivedOrderDateCalc != value)
                {
                    _clientReceivedOrderDateCalc = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    UpdateClaimSubmissionTerm();
                    OnPropertyChanged();
                }
            }
        }

        //Дата_рiшення_вiдправлено_LUA
        private DateTime? _decisionSentLuaDate;
        public DateTime? DecisionSentLuaDate
        {
            get => _decisionSentLuaDate;
            set
            {
                if (_decisionSentLuaDate != value)
                {



                    _decisionSentLuaDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    IsKpiDone = OrderModelHelper.UpdateKpiStatus(IsKpiDone, _decisionDeadlineLua, _decisionSentLuaDate);
                    OnPropertyChanged();
                }
            }
        }


        //Дата_запиту_додаткової_iнформацiї
        private DateTime? _additionalInfoRequestDate;
        public DateTime? AdditionalInfoRequestDate
        {
            get => _additionalInfoRequestDate;
            set
            {
                if (_additionalInfoRequestDate != value)
                {
                    _additionalInfoRequestDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }


        //Термiн_подання_рекламацiї_днi
        private string? _claimSubmissionTermDays;
        public string? ClaimSubmissionTermDays
        {
            get => _claimSubmissionTermDays;
            set
            {
                if (_claimSubmissionTermDays != value)
                {
                    _claimSubmissionTermDays = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }


        //Крайнiй_термiн_вiдправки_рiшення_LUA_2_3_роб_днi
        private DateTime? _decisionDeadlineLua;
        public DateTime? DecisionDeadlineLua
        {
            get => _decisionDeadlineLua;
            set
            {
                if (_decisionDeadlineLua != value)
                {
                    _decisionDeadlineLua = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    IsKpiDone = OrderModelHelper.UpdateKpiStatus(IsKpiDone, _decisionDeadlineLua, _decisionSentLuaDate);
                    OnPropertyChanged();
                }
            }
        }


        //KPI_виконано_да_нi
        private string? _isKpiDone;
        public string? IsKpiDone
        {
            get => _isKpiDone;
            set
            {
                if (_isKpiDone != value)
                {
                    _isKpiDone = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }


        //номер_акту
        private string? _actNumber;
        public string? ActNumber
        {
            get => _actNumber;
            set
            {
                if (_actNumber != value)
                {
                    _actNumber = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }


        //дата_акту
        private DateTime? _actDate;
        public DateTime? ActDate
        {
            get => _actDate;
            set
            {
                if (_actDate != value)
                {
                    _actDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_вiдвантаження
        private DateTime? _shippingDate;
        public DateTime? ShippingDate
        {
            get => _shippingDate;
            set
            {
                if (_shippingDate != value)
                {
                    _shippingDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                   ShippingMonth = value.HasValue ? value.Value.Month : null;
                    ClientReceivedOrderDateCalc = OrderModelHelper.UpdateClientReceivedOrderDate(_shippingDate, _recipientCity); 
                    OnPropertyChanged();
                }
            }
        }
        //Клiєнт_назва
        private string? _clientName;
        public string? ClientName
        {
            get => _clientName;
            set
            {
                if (_clientName != value)
                {
                    _clientName = value;
                        State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Мiсто_отримувача
        private string? _recipientCity;
        public string? RecipientCity
        {
            get => _recipientCity;
            set
            {
                if (_recipientCity != value)
                {
                    _recipientCity = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    ClientReceivedOrderDateCalc = OrderModelHelper.UpdateClientReceivedOrderDate(_shippingDate, _recipientCity);
                    OnPropertyChanged();
                }
            }
        }
        //Штрих_код_товару
        private string? _productBarcode;
        public string? ProductBarcode
        {
            get => _productBarcode;
            set
            {
                if (_productBarcode != value)
                {
                    _productBarcode = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Тип_товару
        private string? _productType;
        public string? ProductType
        {
            get => _productType;
            set
            {
                if (_productType != value)
                {
                    _productType = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //ЛОТ
        private string? _lot;
        public string? Lot
        {
            get => _lot;
            set
            {
                if (_lot != value)
                {
                    _lot = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Кiл_ть_в_док_Лореаль
        private string? _qtyInLorealDoc;
        public string? QtyInLorealDoc
        {
            get => _qtyInLorealDoc;
            set
            {
                if (_qtyInLorealDoc != value)
                {
                    _qtyInLorealDoc = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Кiл_ть_вiдвантажено_Рефлекс
        private string? _qtyShippedReflex;
        public string? QtyShippedReflex
        {
            get => _qtyShippedReflex;
            set
            {
                if (_qtyShippedReflex != value)
                {
                    _qtyShippedReflex = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Кiл_ть_в_рекламацiї_шт
        private double? _qtyInClaimPcs;
        public double? QtyInClaimPcs
        {
            get => _qtyInClaimPcs;
            set
            {
                _qtyInClaimPcs = value;
                State = OrderModelHelper.MarkAsModified(State);
                var result = OrderModelHelper.CalculateBoxes(_qtyInClaimPcs, _pcb);
                FullBoxesInClaim = result.FullBoxes;
                PcsOutsideBox = result.OutsideBox;
                OnPropertyChanged();
            }
        }
        //ТИП_рекламацiї
        private string? _claimType;
        public string? ClaimType
        {
            get => _claimType;
            set
            {
                if (_claimType != value)
                {
                    _claimType = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //PCB
        private double? _pcb;
        public double? Pcb
        {
            get => _pcb;
            set
            {
                if (_pcb != value)
                {
                    _pcb = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    var result = OrderModelHelper.CalculateBoxes(_qtyInClaimPcs, _pcb);
                    FullBoxesInClaim = result.FullBoxes;
                    PcsOutsideBox = result.OutsideBox;



                    OnPropertyChanged();
                }
            }
        }
        //Мiнiмум_вiдвантажень
        private string? _minShipments;
        public string? MinShipments
        {
            get => _minShipments;
            set
            {
                if (_minShipments != value)
                {
                    _minShipments = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Коробiв_в_рекламацiї_повних
        private int? _fullBoxesInClaim;
        public int? FullBoxesInClaim
        {
            get => _fullBoxesInClaim;
            set
            {
                if (_fullBoxesInClaim != value)
                {
                    _fullBoxesInClaim = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Штук_по_за_короба
        private int? _pcsOutsideBox;
        public int? PcsOutsideBox
        {
            get => _pcsOutsideBox;
            set
            {
                if (_pcsOutsideBox != value)
                {
                    _pcsOutsideBox = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Лейбування_да_нi
        private string? _isLabeling;
        public string? IsLabeling
        {
            get => _isLabeling;
            set
            {
                if (_isLabeling != value)
                {
                    _isLabeling = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Блист_да_нi
        private string? _isBlist;
        public string? IsBlist
        {
            get => _isBlist;
            set
            {
                if (_isBlist != value)
                {
                    _isBlist = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дiивзiон
        private string? _division;
        public string? Division
        {
            get => _division;
            set
            {
                if (_division != value)
                {
                    _division = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Група_продукцiї
        private string? _productGroup;
        public string? ProductGroup
        {
            get => _productGroup;
            set
            {
                if (_productGroup != value)
                {
                    _productGroup = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Коментарi
        private string? _comments;
        public string? Comments
        {
            get => _comments;
            set
            {
                if (_comments != value)
                {
                    _comments = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Наявнiсть_фото_по_браку
        private string? _hasDefectPhotos;
        public string? HasDefectPhotos
        {
            get => _hasDefectPhotos;
            set
            {
                if (_hasDefectPhotos != value)
                {
                    _hasDefectPhotos = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Рiшення_FM
        private string? _fMdecision;
        public string? FMdecision
        {
            get => _fMdecision;
            set
            {
                if (_fMdecision != value)
                {
                    _fMdecision = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Пiдтверджена_кiлькiсть
        private string? _confirmedQuantity;
        public string? ConfirmedQuantity
        {
            get => _confirmedQuantity;
            set
            {
                if (_confirmedQuantity != value)
                {
                    _confirmedQuantity = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вiдповiдальнiсть
        private string? _rsponsibility;
        public string? Responsibility
        {
            get => _rsponsibility;
            set
            {
                if (_rsponsibility != value)
                {
                    _rsponsibility = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Обгрунтування_вiдповiдi_на_рекламацiю
        private string? _claimResponseJustification;
        public string? ClaimResponseJustification
        {
            get => _claimResponseJustification;
            set
            {
                if (_claimResponseJustification != value)
                {
                    _claimResponseJustification = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_проводки_для_пiдтверджених_надлишкiв_нестач
        private DateTime? _postingDateSurplusShortage;
        public DateTime? PostingDateSurplusShortage
        {
            get => _postingDateSurplusShortage;
            set
            {
                if (_postingDateSurplusShortage != value)
                {
                    _postingDateSurplusShortage = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Повернення_або_Списання_для_надлишкiв_нестач
        private string? _returnOrWriteOff;
        public string? ReturnOrWriteOff
        {
            get => _returnOrWriteOff;
            set
            {
                if (_returnOrWriteOff != value)
                {
                    _returnOrWriteOff = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_отримання_повернення_надлишкiв
        private DateTime? _surplusReturnReceivedDate;
        public DateTime? SurplusReturnReceivedDate
        {
            get => _surplusReturnReceivedDate;
            set
            {
                if (_surplusReturnReceivedDate != value)
                {
                    _surplusReturnReceivedDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Кiл_ть_надлишкiв_прийнято
        private string? _qtySurplusAccepted;
        public string? QtySurplusAccepted
        {
            get => _qtySurplusAccepted;
            set
            {
                if (_qtySurplusAccepted != value)
                {
                    _qtySurplusAccepted = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Тип_проблеми
        private string? _problemType;
        public string? ProblemType
        {
            get => _problemType;
            set
            {
                if (_problemType != value)
                {
                    _problemType = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вiдео
        private string? _video;
        public string? Video
        {
            get => _video;
            set
            {
                if (_video != value)
                {
                    _video = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Результат_аналiзу
        private string? _analysisResult;
        public string? AnalysisResult
        {
            get => _analysisResult;
            set
            {
                if (_analysisResult != value)
                {
                    _analysisResult = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Винний
        private string? _guiltyParty;
        public string? GuiltyParty
        {
            get => _guiltyParty;
            set
            {
                if (_guiltyParty != value)
                {
                    _guiltyParty = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        private string? _a13;
        public string? A13
        {
            get => _a13;
            set
            {
                if (_a13 != value)
                {
                    _a13 = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        private string? _a62;
        public string? A62
        {
            get => _a62;
            set
            {
                if (_a62 != value)
                {
                    _a62 = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Номер_мисiї
        private string? _missionNumber;
        public string? MissionNumber
        {
            get => _missionNumber;
            set
            {
                if (_missionNumber != value)
                {
                    _missionNumber = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Як_збирався
        private string? _collectionMethod;
        public string? CollectionMethod
        {
            get => _collectionMethod;
            set
            {
                if (_collectionMethod != value)
                {
                    _collectionMethod = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Номер_Балеа
        private string? _baleaNumber;
        public string? BaleaNumber
        {
            get => _baleaNumber;
            set
            {
                if (_baleaNumber != value)
                {
                    _baleaNumber = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Miсце_вiдбору
        private string? _pickingLocation;
        public string? PickingLocation
        {
            get => _pickingLocation;
            set
            {
                if (_pickingLocation != value)
                {
                    _pickingLocation = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Логiн_збиральника
        private string? _pickerLogin;
        public string? PickerLogin      
        {
            get => _pickerLogin;
            set
            {
                if (_pickerLogin != value)
                {
                    _pickerLogin = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //дата та час сборки
        private string? _acemblyDateTime;
        public string? AcemblyDateTime
        {
            get => _acemblyDateTime;
            set
            {
                if (_acemblyDateTime != value)
                {
                    _acemblyDateTime = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }

        //Тарирование
        private string? _taring;
        public string? Taring
        {
            get => _taring;
            set
            {
                if (_taring != value)
                {
                    _taring = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Barcode_Override
        private string? _barcodeOverride;
        public string? BarcodeOverride
        {
            get => _barcodeOverride;
            set
            {
                if (_barcodeOverride != value)
                {
                    _barcodeOverride = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Antitraffic_override
        private string? _antitrafficOverride;
        public string? AntitrafficOverride
        {
            get => _antitrafficOverride;
            set
            {
                if (_antitrafficOverride != value)
                {
                    _antitrafficOverride = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вага
        private string? _weight;
        public string? Weight
        {
            get => _weight;
            set
            {
                if (_weight != value)
                {
                    _weight = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_перевiрки_замовлення
        private DateTime? _orderCheckDate;
        public DateTime? OrderCheckDate
        {
            get => _orderCheckDate;
            set
            {
                if (_orderCheckDate != value)
                {
                    _orderCheckDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вiдбiр
        private string? _picking;
        public string? Picking
        {
            get => _picking;
            set
            {
                if (_picking != value)
                {
                    _picking = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Кiл_ть_одиницi_вiдбору
        private string? _qtyPickingUnits;
        public string? QtyPickingUnits
        {
            get => _qtyPickingUnits;
            set
            {
                if (_qtyPickingUnits != value)
                {
                    _qtyPickingUnits = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вага_1шт_кг
        private string? _weightPerPcKg;
        public string? WeightPerPcKg
        {
            get => _weightPerPcKg;
            set
            {
                if (_weightPerPcKg != value)
                {
                    _weightPerPcKg = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Вага_одиницi_вiдбору_кг
        private string? _weightPerPickingUnitKg;
        public string? WeightPerPickingUnitKg
        {
            get => _weightPerPickingUnitKg;
            set
            {
                if (_weightPerPickingUnitKg != value)
                {
                    _weightPerPickingUnitKg = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Теоретична_вага_лiнiї_кг
        private string? _theoreticalLineWeightKg;
        public string? TheoreticalLineWeightKg
        {
            get => _theoreticalLineWeightKg;
            set
            {
                if (_theoreticalLineWeightKg != value)
                {
                    _theoreticalLineWeightKg = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Реальна_вага_лiнiї_кг
        private string? _realLineWeightKg;
        public string? RealLineWeightKg
        {
            get => _realLineWeightKg;
            set
            {
                if (_realLineWeightKg != value)
                {
                    _realLineWeightKg = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Рiзн_у_вазi_кг_реал_теор
        private string? _weightDiffRealTheorKg;
        public string? WeightDiffRealTheorKg
        {
            get => _weightDiffRealTheorKg;
            set
            {
                if (_weightDiffRealTheorKg != value)
                {
                    _weightDiffRealTheorKg = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Толерантнiсть
        private string? _tolerance;
        public string? Tolerance
        {
            get => _tolerance;
            set
            {
                if (_tolerance != value)
                {
                    _tolerance = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_консолiдацiї
        private string? _consolidationDate;
        public string? ConsolidationDate
        {
            get => _consolidationDate;
            set
            {
                if (_consolidationDate != value)
                {
                    _consolidationDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Час_вiдвантаження
        private string? _shippingTime;
        public string? ShippingTime
        {
            get => _shippingTime;
            set
            {
                if (_shippingTime != value)
                {
                    _shippingTime = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Хто_вiдвантажував
        private string? _shippedBy;
        public string? ShippedBy
        {
            get => _shippedBy;
            set
            {
                if (_shippedBy != value)
                {
                    _shippedBy = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Рампа
        private string? _ramp;
        public string? Ramp
        {
            get => _ramp;
            set
            {
                if (_ramp != value)
                {
                    _ramp = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Мiсяць_вiдвантаження
        private int? _shippingMonth;
        public int? ShippingMonth
        {
            get => _shippingMonth;
            set
            {
            
                _shippingMonth = value;
                OnPropertyChanged();
            }
        }
        //Надлишки_для_перегляду_рекламацiй_по_нестачам
        private string? _surplusForReview;
        public string? SurplusForReview
        {
            get => _surplusForReview;
            set
            {
                // Проверяем только на неравенство. 
                // Если старое было null, а новое "A" — это уже модификация.
                if (_surplusForReview != value)
                {
                    _surplusForReview = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }
        //Дата_перегляду_рекламацiї
        private DateTime? _claimReviewDate;
        public DateTime? ClaimReviewDate
        {
            get => _claimReviewDate;
            set
            {
                if (_claimReviewDate != value)
                {
                    _claimReviewDate = value;
                    State = OrderModelHelper.MarkAsModified(State);
                    OnPropertyChanged();
                }
            }
        }

        //для нових записів
        private DateTime? _updateRecordDate;
        public DateTime? UpdateRecordDate
        {
            get => _updateRecordDate;
            set 
            {
                _updateRecordDate = value;
                OnPropertyChanged();
            } 
        }








        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

     


    }
}
