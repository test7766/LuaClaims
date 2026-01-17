using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuaClaims.Migrations
{
    /// <inheritdoc />
    public partial class Migration1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ColumnTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Columns = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColumnTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Article = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientReceivedOrderDateCalc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DecisionSentLuaDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdditionalInfoRequestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClaimSubmissionTermDays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecisionDeadlineLua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsKpiDone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShippingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClientName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipientCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductBarcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyInLorealDoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyShippedReflex = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyInClaimPcs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Pcb = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinShipments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullBoxesInClaim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PcsOutsideBox = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsLabeling = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBlist = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Division = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasDefectPhotos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FMdecision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConfirmedQuantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Responsibility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimResponseJustification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostingDateSurplusShortage = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnOrWriteOff = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurplusReturnReceivedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    QtySurplusAccepted = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProblemType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Video = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnalysisResult = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuiltyParty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    A13 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    A62 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MissionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaleaNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickingLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickerLogin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Taring = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BarcodeOverride = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AntitrafficOverride = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Weight = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderCheckDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Picking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QtyPickingUnits = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeightPerPcKg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeightPerPickingUnitKg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TheoreticalLineWeightKg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RealLineWeightKg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeightDiffRealTheorKg = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tolerance = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsolidationDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippingTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ramp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShippingMonth = table.Column<int>(type: "int", nullable: false),
                    SurplusForReview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimReviewDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ColumnTemplates");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
