
using Microsoft.EntityFrameworkCore;
using TradeWarehouse.Web.Models;

namespace TradeWarehouse.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<DeliveryItem> DeliveryItems => Set<DeliveryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderItem>()
            .HasKey(x => new { x.OrderId, x.ProductId });

        modelBuilder.Entity<DeliveryItem>()
            .HasKey(x => new { x.DeliveryId, x.ProductId });

        modelBuilder.Entity<Role>()
            .HasIndex(x => x.Name).IsUnique();

        modelBuilder.Entity<Status>()
            .HasIndex(x => x.Name).IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(x => x.Login).IsUnique();

        modelBuilder.Entity<Client>()
            .HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(x => x.Article).IsUnique();

        modelBuilder.Entity<Employee>()
            .HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Client)
            .WithMany()
            .HasForeignKey(x => x.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(x => x.Status)
            .WithMany()
            .HasForeignKey(x => x.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Delivery>()
            .HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Delivery>()
            .HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Delivery>()
            .HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Order)
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(x => x.Warehouse)
            .WithMany()
            .HasForeignKey(x => x.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DeliveryItem>()
            .HasOne(x => x.Delivery)
            .WithMany()
            .HasForeignKey(x => x.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DeliveryItem>()
            .HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Role>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_role_name",
                "name IN ('администратор', 'сотрудник')"));

        modelBuilder.Entity<Status>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_status_name",
                "name IN ('создан', 'в обработке', 'выполнен', 'отменен')"));

        modelBuilder.Entity<Client>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_client_phone",
                "phone ~ '^\\+7[0-9]{10}$'"));

        modelBuilder.Entity<Warehouse>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_warehouse_house",
                "house_number > 0"));

        modelBuilder.Entity<Order>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_orders_date",
                "order_date <= CURRENT_TIMESTAMP"));

        modelBuilder.Entity<Delivery>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_delivery_date",
                "delivery_date <= CURRENT_TIMESTAMP"));

        modelBuilder.Entity<Product>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_product_price",
                "sale_price >= 0"));

        modelBuilder.Entity<Product>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_product_type",
                "product_type IN ('Собственное производство', 'Внешний поставщик')"));

        modelBuilder.Entity<Product>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_product_supplier",
                "(product_type = 'Внешний поставщик' AND supplier_id IS NOT NULL) OR " +
                "(product_type = 'Собственное производство' AND supplier_id IS NULL)"));

        modelBuilder.Entity<OrderItem>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_order_item_quantity",
                "quantity > 0"));

        modelBuilder.Entity<DeliveryItem>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_delivery_item_quantity",
                "quantity > 0"));
    }
}
