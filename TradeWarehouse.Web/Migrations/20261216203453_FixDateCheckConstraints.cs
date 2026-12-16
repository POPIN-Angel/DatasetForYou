using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeWarehouse.Web.Migrations
{
    /// <inheritdoc />
    public partial class FixDateCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_orders_date",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery");

            migrationBuilder.AddCheckConstraint(
                name: "CK_orders_date",
                table: "orders",
                sql: "order_date <= CURRENT_TIMESTAMP");

            migrationBuilder.AddCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery",
                sql: "delivery_date <= CURRENT_TIMESTAMP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_orders_date",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery");

            migrationBuilder.AddCheckConstraint(
                name: "CK_orders_date",
                table: "orders",
                sql: "order_date <= CURRENT_DATE");

            migrationBuilder.AddCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery",
                sql: "delivery_date <= CURRENT_DATE");
        }
    }
}
