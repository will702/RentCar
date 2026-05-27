using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentCar.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MsCar",
                columns: table => new
                {
                    Car_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    license_plate = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    number_of_car_seats = table.Column<int>(type: "int", nullable: false),
                    Transmission = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    price_per_day = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsCar", x => x.Car_id);
                });

            migrationBuilder.CreateTable(
                name: "MsCustomer",
                columns: table => new
                {
                    Customer_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    driver_license_number = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsCustomer", x => x.Customer_id);
                });

            migrationBuilder.CreateTable(
                name: "MsEmployee",
                columns: table => new
                {
                    Employee_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Position = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsEmployee", x => x.Employee_id);
                });

            migrationBuilder.CreateTable(
                name: "MsCarImages",
                columns: table => new
                {
                    Image_car_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    image_link = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    FK_Car_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsCarImages", x => x.Image_car_id);
                    table.ForeignKey(
                        name: "FK_MsCarImages_MsCar_FK_Car_id",
                        column: x => x.FK_Car_id,
                        principalTable: "MsCar",
                        principalColumn: "Car_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrRental",
                columns: table => new
                {
                    Rental_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    rental_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    return_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    total_price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    payment_status = table.Column<bool>(type: "bit", nullable: false),
                    FK_customer_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FK_car_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrRental", x => x.Rental_id);
                    table.ForeignKey(
                        name: "FK_TrRental_MsCar_FK_car_id",
                        column: x => x.FK_car_id,
                        principalTable: "MsCar",
                        principalColumn: "Car_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrRental_MsCustomer_FK_customer_id",
                        column: x => x.FK_customer_id,
                        principalTable: "MsCustomer",
                        principalColumn: "Customer_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrMaintenance",
                columns: table => new
                {
                    Maintenance_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    maintenance_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FK_car_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    FK_employee_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrMaintenance", x => x.Maintenance_id);
                    table.ForeignKey(
                        name: "FK_TrMaintenance_MsCar_FK_car_id",
                        column: x => x.FK_car_id,
                        principalTable: "MsCar",
                        principalColumn: "Car_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrMaintenance_MsEmployee_FK_employee_id",
                        column: x => x.FK_employee_id,
                        principalTable: "MsEmployee",
                        principalColumn: "Employee_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LtPayment",
                columns: table => new
                {
                    Payment_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    payment_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    payment_method = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FK_rental_id = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtPayment", x => x.Payment_id);
                    table.ForeignKey(
                        name: "FK_LtPayment_TrRental_FK_rental_id",
                        column: x => x.FK_rental_id,
                        principalTable: "TrRental",
                        principalColumn: "Rental_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LtPayment_FK_rental_id",
                table: "LtPayment",
                column: "FK_rental_id");

            migrationBuilder.CreateIndex(
                name: "IX_MsCarImages_FK_Car_id",
                table: "MsCarImages",
                column: "FK_Car_id");

            migrationBuilder.CreateIndex(
                name: "IX_MsCustomer_Email",
                table: "MsCustomer",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrMaintenance_FK_car_id",
                table: "TrMaintenance",
                column: "FK_car_id");

            migrationBuilder.CreateIndex(
                name: "IX_TrMaintenance_FK_employee_id",
                table: "TrMaintenance",
                column: "FK_employee_id");

            migrationBuilder.CreateIndex(
                name: "IX_TrRental_FK_car_id",
                table: "TrRental",
                column: "FK_car_id");

            migrationBuilder.CreateIndex(
                name: "IX_TrRental_FK_customer_id",
                table: "TrRental",
                column: "FK_customer_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LtPayment");

            migrationBuilder.DropTable(
                name: "MsCarImages");

            migrationBuilder.DropTable(
                name: "TrMaintenance");

            migrationBuilder.DropTable(
                name: "TrRental");

            migrationBuilder.DropTable(
                name: "MsEmployee");

            migrationBuilder.DropTable(
                name: "MsCar");

            migrationBuilder.DropTable(
                name: "MsCustomer");
        }
    }
}
