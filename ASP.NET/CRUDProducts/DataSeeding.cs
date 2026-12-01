protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // category entity
    modelBuilder.Entity<Category>().HasData(
        new Category { CategoryId = 1, CategoryName = "Electronics" },
        new Category { CategoryId = 2, CategoryName = "Appliances" },
        new Category { CategoryId = 3, CategoryName = "Clothing" },
        new Category { CategoryId = 4, CategoryName = "Books" }
    );

    // product entity
    modelBuilder.Entity<Product>().HasData(
        new Product { ProductId = 1, ProductName = "Laptop", Price = 1200, CategoryId = 1 },
        new Product { ProductId = 2, ProductName = "Tablet", Price = 600, CategoryId = 1 },
        new Product { ProductId = 3, ProductName = "Dishwasher", Price = 800, CategoryId = 2 },
        new Product { ProductId = 4, ProductName = "Refrigerator", Price = 1000, CategoryId = 2 },
        new Product { ProductId = 5, ProductName = "Jacket", Price = 120, CategoryId = 3 },
        new Product { ProductId = 6, ProductName = "Fiction Novel", Price = 25, CategoryId = 4 }
    );
}
