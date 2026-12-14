using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Models;

namespace TradeWarehouse.Web.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = "администратор" },
                new Role { Name = "сотрудник" }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Statuses.AnyAsync())
        {
            db.Statuses.AddRange(
                new Status { Name = "создан" },
                new Status { Name = "в обработке" },
                new Status { Name = "выполнен" },
                new Status { Name = "отменен" }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Suppliers.AnyAsync())
        {
            db.Suppliers.AddRange(
                new Supplier
                {
                    Name = "ООО ТехноСнаб",
                    Phone = "+79991112233",
                    Email = "techno@example.com"
                },
                new Supplier
                {
                    Name = "ООО ПромТорг",
                    Phone = "+79994445566",
                    Email = "prom@example.com"
                }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Clients.AnyAsync())
        {
            db.Clients.AddRange(
                new Client
                {
                    Name = "Иванов Иван",
                    Phone = "+79990001122",
                    Email = "ivanov@example.com"
                },
                new Client
                {
                    Name = "Петров Петр",
                    Phone = "+79990003344",
                    Email = "petrov@example.com"
                }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Warehouses.AnyAsync())
        {
            db.Warehouses.AddRange(
                new Warehouse
                {
                    Name = "Центральный склад",
                    City = "Москва",
                    Street = "Ленина",
                    HouseNumber = 10
                },
                new Warehouse
                {
                    Name = "Северный склад",
                    City = "Санкт-Петербург",
                    Street = "Мира",
                    HouseNumber = 15
                }
            );

            await db.SaveChangesAsync();
        }

        var adminRole = await db.Roles.FirstAsync(x => x.Name == "администратор");
        var employeeRole = await db.Roles.FirstAsync(x => x.Name == "сотрудник");
        var hasher = new PasswordHasher<Employee>();

        var existingAdmin = await db.Employees.FirstOrDefaultAsync(x => x.Login == "admin");
        if (existingAdmin == null)
        {
            existingAdmin = new Employee
            {
                Login = "admin",
                LastName = "Администратор",
                FirstName = "Главный",
                RoleId = adminRole.RoleId
            };
            db.Employees.Add(existingAdmin);
        }
        existingAdmin.PasswordHash = hasher.HashPassword(existingAdmin, "admin");

        var existingUser = await db.Employees.FirstOrDefaultAsync(x => x.Login == "user");
        if (existingUser == null)
        {
            existingUser = new Employee
            {
                Login = "user",
                LastName = "Сотрудник",
                FirstName = "Тестовый",
                RoleId = employeeRole.RoleId
            };
            db.Employees.Add(existingUser);
        }
        existingUser.PasswordHash = hasher.HashPassword(existingUser, "user");

        await db.SaveChangesAsync();

        if (!await db.Products.AnyAsync())
        {
            var supplier = await db.Suppliers.FirstAsync();

            db.Products.AddRange(
                new Product
                {
                    Name = "Кабель силовой",
                    Article = "ART-00001",
                    ProductType = "Внешний поставщик",
                    SupplierId = supplier.SupplierId,
                    SalePrice = 1500
                },
                new Product
                {
                    Name = "Стол производственный",
                    Article = "ART-00002",
                    ProductType = "Собственное производство",
                    SupplierId = null,
                    SalePrice = 8500
                }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Orders.AnyAsync())
        {
            var client = await db.Clients.FirstAsync();
            var employee = await db.Employees.FirstAsync(x => x.Login == "user");
            var status = await db.Statuses.FirstAsync(x => x.Name == "создан");
            var order = new Order
            {
                ClientId = client.ClientId,
                EmployeeId = employee.EmployeeId,
                StatusId = status.StatusId,
                OrderDate = DateTime.UtcNow,
                City = "Москва",
                Street = "Ленина",
                HouseNumber = 10
            };
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var product = await db.Products.OrderBy(x => x.ProductId).FirstAsync();
            var warehouse = await db.Warehouses.FirstAsync();
            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.OrderId,
                ProductId = product.ProductId,
                WarehouseId = warehouse.WarehouseId,
                Quantity = 3
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Deliveries.AnyAsync())
        {
            var employee = await db.Employees.FirstAsync(x => x.Login == "user");
            var warehouse = await db.Warehouses.FirstAsync();
            var supplier = await db.Suppliers.FirstAsync();
            var delivery = new Delivery
            {
                EmployeeId = employee.EmployeeId,
                WarehouseId = warehouse.WarehouseId,
                SupplierId = supplier.SupplierId,
                DeliveryDate = DateTime.UtcNow
            };
            db.Deliveries.Add(delivery);
            await db.SaveChangesAsync();

            var product = await db.Products.OrderBy(x => x.ProductId).FirstAsync();
            db.DeliveryItems.Add(new DeliveryItem
            {
                DeliveryId = delivery.DeliveryId,
                ProductId = product.ProductId,
                Quantity = 10
            });
            await db.SaveChangesAsync();
        }
    }
}
