 using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductAPI.Migrations
{
    /// <inheritdoc />
    public partial class fixFieldAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Accounts_AccountId",
                table: "Carts");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Accounts_AccountId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Accounts_AccountId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_AccountId",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Orders_AccountId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Carts_AccountId",
                table: "Carts");

            migrationBuilder.AddColumn<string>(
                name: "AccountId1",
                table: "Reviews",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountId1",
                table: "Orders",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Id",
                table: "Accounts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "CartId",
                table: "Accounts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_AccountId1",
                table: "Reviews",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AccountId1",
                table: "Orders",
                column: "AccountId1");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CartId",
                table: "Accounts",
                column: "CartId");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Carts_CartId",
                table: "Accounts",
                column: "CartId",
                principalTable: "Carts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Accounts_AccountId1",
                table: "Orders",
                column: "AccountId1",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Accounts_AccountId1",
                table: "Reviews",
                column: "AccountId1",
                principalTable: "Accounts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Carts_CartId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Accounts_AccountId1",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Accounts_AccountId1",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Reviews_AccountId1",
                table: "Reviews");

            migrationBuilder.DropIndex(
                name: "IX_Orders_AccountId1",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Accounts_CartId",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CartId",
                table: "Accounts");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "Accounts",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_AccountId",
                table: "Reviews",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_AccountId",
                table: "Orders",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_AccountId",
                table: "Carts",
                column: "AccountId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Accounts_AccountId",
                table: "Carts",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Accounts_AccountId",
                table: "Orders",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Accounts_AccountId",
                table: "Reviews",
                column: "AccountId",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
