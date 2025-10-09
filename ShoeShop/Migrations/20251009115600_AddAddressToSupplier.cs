using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ShoeShop.Migrations
{
    /// <inheritdoc />
    public partial class AddAddressToSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContactInfo",
                table: "Suppliers",
                newName: "ContactNumber");

            migrationBuilder.RenameColumn(
                name: "OrderDate",
                table: "PurchaseOrders",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Suppliers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "Shoes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "PurchaseOrders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ShoeId",
                table: "PurchaseOrders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "ContactNumber", "Name" },
                values: new object[,]
                {
                    { 1, "Manila", "0917-000-1111", "Acme Shoes Co." },
                    { 2, "Cebu", "0917-222-3333", "Beta Supply" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Shoes_SupplierId",
                table: "Shoes",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_ShoeId",
                table: "PurchaseOrders",
                column: "ShoeId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Shoes_ShoeId",
                table: "PurchaseOrders",
                column: "ShoeId",
                principalTable: "Shoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Shoes_Suppliers_SupplierId",
                table: "Shoes",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Shoes_ShoeId",
                table: "PurchaseOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_Shoes_Suppliers_SupplierId",
                table: "Shoes");

            migrationBuilder.DropIndex(
                name: "IX_Shoes_SupplierId",
                table: "Shoes");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_ShoeId",
                table: "PurchaseOrders");

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "Shoes");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ShoeId",
                table: "PurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "ContactNumber",
                table: "Suppliers",
                newName: "ContactInfo");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "PurchaseOrders",
                newName: "OrderDate");
        }
    }
}
