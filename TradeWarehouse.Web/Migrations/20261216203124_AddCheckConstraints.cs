using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeWarehouse.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_warehouse_house",
                table: "warehouse",
                sql: "house_number > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_status_name",
                table: "status",
                sql: "name IN ('создан', 'в обработке', 'выполнен', 'отменен')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_role_name",
                table: "role",
                sql: "name IN ('администратор', 'сотрудник')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_product_price",
                table: "product",
                sql: "sale_price >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_product_supplier",
                table: "product",
                sql: "(product_type = 'Внешний поставщик' AND supplier_id IS NOT NULL) OR (product_type = 'Собственное производство' AND supplier_id IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_product_type",
                table: "product",
                sql: "product_type IN ('Собственное производство', 'Внешний поставщик')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_orders_date",
                table: "orders",
                sql: "order_date <= CURRENT_DATE");

            migrationBuilder.AddCheckConstraint(
                name: "CK_order_item_quantity",
                table: "order_item",
                sql: "quantity > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_delivery_item_quantity",
                table: "delivery_item",
                sql: "quantity > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery",
                sql: "delivery_date <= CURRENT_DATE");

            migrationBuilder.AddCheckConstraint(
                name: "CK_client_phone",
                table: "client",
                sql: "phone ~ '^\\+7[0-9]{10}$'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_warehouse_house",
                table: "warehouse");

            migrationBuilder.DropCheckConstraint(
                name: "CK_status_name",
                table: "status");

            migrationBuilder.DropCheckConstraint(
                name: "CK_role_name",
                table: "role");

            migrationBuilder.DropCheckConstraint(
                name: "CK_product_price",
                table: "product");

            migrationBuilder.DropCheckConstraint(
                name: "CK_product_supplier",
                table: "product");

            migrationBuilder.DropCheckConstraint(
                name: "CK_product_type",
                table: "product");

            migrationBuilder.DropCheckConstraint(
                name: "CK_orders_date",
                table: "orders");

            migrationBuilder.DropCheckConstraint(
                name: "CK_order_item_quantity",
                table: "order_item");

            migrationBuilder.DropCheckConstraint(
                name: "CK_delivery_item_quantity",
                table: "delivery_item");

            migrationBuilder.DropCheckConstraint(
                name: "CK_delivery_date",
                table: "delivery");

            migrationBuilder.DropCheckConstraint(
                name: "CK_client_phone",
                table: "client");
        }
    }
}
