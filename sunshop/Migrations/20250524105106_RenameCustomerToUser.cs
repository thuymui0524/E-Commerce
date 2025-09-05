using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sunshop.Migrations
{
    /// <inheritdoc />

    public partial class RenameCustomerToUser : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop FK cũ
            migrationBuilder.DropForeignKey(name: "FK_Orders_Customers_CustomerId", table: "Orders");
            migrationBuilder.DropForeignKey(name: "FK_Carts_Customers_CustomerId", table: "Carts");
            migrationBuilder.DropForeignKey(name: "FK_Reviews_Customers_CustomerId", table: "Reviews");

            // Rename table Customers -> Users
            migrationBuilder.RenameTable(name: "Customers", newName: "Users");

            // Rename PK column
            migrationBuilder.RenameColumn(name: "CustomerId", table: "Users", newName: "UserId");

            // Rename FK columns trong các bảng khác
            migrationBuilder.RenameColumn(name: "CustomerId", table: "Orders", newName: "UserId");
            migrationBuilder.RenameColumn(name: "CustomerId", table: "Carts", newName: "UserId");
            migrationBuilder.RenameColumn(name: "CustomerId", table: "Reviews", newName: "UserId");

            // Recreate PK (nếu cần, EF thường tự xử lý)

            // Tạo FK mới với tên mới
            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UserId",
                table: "Orders",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Users_UserId",
                table: "Carts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Users_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Ngược lại đổi tên User -> Customer

            migrationBuilder.DropForeignKey(name: "FK_Orders_Users_UserId", table: "Orders");
            migrationBuilder.DropForeignKey(name: "FK_Carts_Users_UserId", table: "Carts");
            migrationBuilder.DropForeignKey(name: "FK_Reviews_Users_UserId", table: "Reviews");

            migrationBuilder.RenameColumn(name: "UserId", table: "Orders", newName: "CustomerId");
            migrationBuilder.RenameColumn(name: "UserId", table: "Carts", newName: "CustomerId");
            migrationBuilder.RenameColumn(name: "UserId", table: "Reviews", newName: "CustomerId");

            migrationBuilder.RenameColumn(name: "UserId", table: "Users", newName: "CustomerId");
            migrationBuilder.RenameTable(name: "Users", newName: "Customers");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Customers_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Customers_CustomerId",
                table: "Carts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customers_CustomerId",
                table: "Reviews",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Cascade);
        }
    }

}
