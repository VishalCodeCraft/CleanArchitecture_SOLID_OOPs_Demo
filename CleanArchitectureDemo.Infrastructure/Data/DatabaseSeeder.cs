using CleanArchitectureDemo.Domain.Entities;
using CleanArchitectureDemo.Domain.ValueObjects;

namespace CleanArchitectureDemo.Infrastructure.Data;

/// <summary>
/// Database seeder for populating initial data.
/// 
/// This class is responsible for seeding the database with sample data
/// when the application starts. This is useful for:
/// - Development and testing
/// - Demonstrating the API with existing data
/// - Learning and interview preparation
/// 
/// SINGLE RESPONSIBILITY PRINCIPLE:
/// - This class is responsible ONLY for seeding initial data
/// - It doesn't contain business logic or data access patterns
/// 
/// Note: In production, you would typically use migrations or separate seeding scripts.
/// This approach is fine for development and learning purposes.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Seeds the database with initial product data.
    /// 
    /// This method creates sample products that demonstrate:
    /// - Different price ranges
    /// - Different stock quantities
    /// - Various product types
    /// 
    /// The method checks if products already exist to avoid duplicate seeding.
    /// </summary>
    /// <param name="context">The database context</param>
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // Check if database already has data
        if (context.Products.Any())
        {
            return; // Database already seeded
        }

        // Create sample products
        var products = new List<Product>
        {
            new Product(
                name: "Laptop Pro 15",
                description: "High-performance laptop with 16GB RAM, 512GB SSD, and Intel i7 processor. Perfect for developers and professionals.",
                price: new Price(1299.99m, "USD"),
                stockQuantity: 25
            ),
            new Product(
                name: "Wireless Mouse",
                description: "Ergonomic wireless mouse with precision tracking and long battery life. Compatible with all operating systems.",
                price: new Price(29.99m, "USD"),
                stockQuantity: 150
            ),
            new Product(
                name: "Mechanical Keyboard",
                description: "RGB backlit mechanical keyboard with Cherry MX switches. Ideal for gaming and typing enthusiasts.",
                price: new Price(149.99m, "USD"),
                stockQuantity: 50
            ),
            new Product(
                name: "4K Monitor 27\"",
                description: "Ultra HD 4K monitor with HDR support and 144Hz refresh rate. Perfect for gaming and professional work.",
                price: new Price(449.99m, "USD"),
                stockQuantity: 30
            ),
            new Product(
                name: "USB-C Hub",
                description: "Multi-port USB-C hub with HDMI, USB 3.0, and SD card reader. Expand your laptop connectivity.",
                price: new Price(39.99m, "USD"),
                stockQuantity: 100
            ),
            new Product(
                name: "Noise-Cancelling Headphones",
                description: "Premium wireless headphones with active noise cancellation and 30-hour battery life.",
                price: new Price(299.99m, "USD"),
                stockQuantity: 40
            ),
            new Product(
                name: "Webcam HD 1080p",
                description: "High-definition webcam with auto-focus and built-in microphone. Perfect for video calls and streaming.",
                price: new Price(79.99m, "USD"),
                stockQuantity: 60
            ),
            new Product(
                name: "Laptop Stand",
                description: "Adjustable aluminum laptop stand for better ergonomics. Fits laptops up to 17 inches.",
                price: new Price(49.99m, "USD"),
                stockQuantity: 75
            )
        };

        // Add products to context
        await context.Products.AddRangeAsync(products);

        // Save changes
        await context.SaveChangesAsync();
    }
}
