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
        new Product { ProductId = 1, ProductName = "Laptop", CategoryId = 1 },
        new Product { ProductId = 2, ProductName = "Tablet", CategoryId = 1 },
        new Product { ProductId = 3, ProductName = "Dishwasher", CategoryId = 2 },
        new Product { ProductId = 4, ProductName = "Refrigerator",  CategoryId = 2 },
        new Product { ProductId = 5, ProductName = "Jacket", CategoryId = 3 },
        new Product { ProductId = 6, ProductName = "Fiction Novel", CategoryId = 4 }
    );
}
