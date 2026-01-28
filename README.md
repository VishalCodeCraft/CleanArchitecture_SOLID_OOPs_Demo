# Clean Architecture Demo - ASP.NET Core Web API

A professional ASP.NET Core Web API project demonstrating **Clean Architecture**, **SOLID principles**, **CQRS pattern**, **Repository pattern**, and **Unit of Work pattern**.

## 🎯 Project Purpose

This project is designed for **learning and interview preparation**. It demonstrates enterprise-level architectural patterns and design principles in a small, focused codebase that's easy to understand and explain.

## 📋 Table of Contents

- [Architecture Overview](#architecture-overview)
- [Project Structure](#project-structure)
- [SOLID Principles](#solid-principles)
- [Design Patterns](#design-patterns)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Key Concepts Explained](#key-concepts-explained)

## 🏗️ Architecture Overview

This project follows **Clean Architecture** (also known as Onion Architecture or Hexagonal Architecture), which organizes code into layers with clear dependencies:

```
┌─────────────────────────────────────┐
│      Presentation Layer (API)       │  ← Controllers, HTTP concerns
├─────────────────────────────────────┤
│      Application Layer               │  ← Use cases, CQRS, DTOs
├─────────────────────────────────────┤
│      Domain Layer                    │  ← Entities, Value Objects, Interfaces
├─────────────────────────────────────┤
│      Infrastructure Layer            │  ← EF Core, Repositories, Database
└─────────────────────────────────────┘
```

### Dependency Flow

- **Dependencies point inward**: Outer layers depend on inner layers
- **Domain layer has no dependencies**: It's the core, framework-agnostic
- **Infrastructure implements Domain interfaces**: Follows Dependency Inversion Principle

## 📁 Project Structure

```
CleanArchitectureDemo/
├── CleanArchitectureDemo.Domain/          # Domain Layer
│   ├── Entities/
│   │   ├── BaseEntity.cs                  # Base entity with common properties
│   │   └── Product.cs                     # Product aggregate root
│   ├── ValueObjects/
│   │   └── Price.cs                       # Price value object
│   └── Repositories/
│       ├── IProductRepository.cs          # Repository interface
│       └── IUnitOfWork.cs                 # Unit of Work interface
│
├── CleanArchitectureDemo.Application/      # Application Layer
│   ├── DTOs/
│   │   └── ProductDto.cs                 # Data Transfer Objects
│   ├── Features/
│   │   └── Products/
│   │       ├── Commands/                  # CQRS Commands (write operations)
│   │       │   ├── CreateProduct/
│   │       │   ├── UpdateProduct/
│   │       │   └── DeleteProduct/
│   │       └── Queries/                   # CQRS Queries (read operations)
│   │           ├── GetProductById/
│   │           └── GetAllProducts/
│   ├── Common/
│   │   ├── Behaviors/
│   │   │   └── ValidationBehavior.cs     # MediatR pipeline behavior
│   │   └── Mappings/
│   │       └── MappingProfile.cs         # Entity to DTO mapping
│   └── DependencyInjection.cs            # DI configuration
│
├── CleanArchitectureDemo.Infrastructure/  # Infrastructure Layer
│   ├── Data/
│   │   ├── ApplicationDbContext.cs       # EF Core DbContext
│   │   ├── DatabaseSeeder.cs            # Database seeder for initial data
│   │   └── Configurations/
│   │       └── ProductConfiguration.cs   # EF Core entity configuration
│   ├── Repositories/
│   │   ├── ProductRepository.cs          # Repository implementation
│   │   └── UnitOfWork.cs                 # Unit of Work implementation
│   └── DependencyInjection.cs            # DI configuration
│
└── CleanArchitectureDemo.API/            # Presentation Layer
    ├── Controllers/
    │   └── ProductsController.cs         # API controller
    └── Program.cs                        # Application startup
```

## 🎨 SOLID Principles

### 1. Single Responsibility Principle (SRP)

**Each class has one reason to change.**

- **Product Entity**: Responsible only for product business logic
- **ProductRepository**: Responsible only for product data access
- **CreateProductCommandHandler**: Responsible only for handling product creation
- **ProductsController**: Responsible only for HTTP concerns

**Example:**

```csharp
// Product entity - only product business logic
public class Product : BaseEntity
{
    public void UpdateName(string newName) { ... }
    public void ReduceStock(int quantity) { ... }
}

// Repository - only data access
public class ProductRepository : IProductRepository
{
    public Task<Product?> GetByIdAsync(int id) { ... }
}
```

### 2. Open/Closed Principle (OCP)

**Open for extension, closed for modification.**

- New features can be added by creating new commands/queries without modifying existing code
- New validators can be added without changing handlers
- New behaviors can be added to MediatR pipeline

**Example:**

```csharp
// Can add new commands without modifying existing code
public class CreateProductCommand : IRequest<ProductDto> { ... }
public class UpdateProductCommand : IRequest<ProductDto> { ... }
// New command: public class ArchiveProductCommand : IRequest<bool> { ... }
```

### 3. Liskov Substitution Principle (LSP)

**Derived classes must be substitutable for their base classes.**

- Repository implementations can be swapped (e.g., in-memory for testing)
- Unit of Work implementations can be swapped
- Handlers implement MediatR interfaces correctly

**Example:**

```csharp
// Any implementation of IProductRepository can be used
IProductRepository repository = new ProductRepository(context);
// Or for testing:
IProductRepository repository = new InMemoryProductRepository();
```

### 4. Interface Segregation Principle (ISP)

**Clients should not depend on interfaces they don't use.**

- `IProductRepository` contains only product-related methods
- Each repository interface is focused and specific
- No "fat" interfaces with unused methods

**Example:**

```csharp
// Focused interface - only product operations
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    // No order-related methods here
}
```

### 5. Dependency Inversion Principle (DIP)

**Depend on abstractions, not concretions.**

- Domain layer defines interfaces (`IProductRepository`, `IUnitOfWork`)
- Infrastructure layer implements them
- Application layer depends on interfaces, not implementations

**Example:**

```csharp
// Domain layer defines the contract
public interface IProductRepository { ... }

// Infrastructure implements it
public class ProductRepository : IProductRepository { ... }

// Application depends on interface
public class CreateProductCommandHandler
{
    private readonly IUnitOfWork _unitOfWork; // Interface, not concrete class
}
```

## 🎯 Design Patterns

### 1. CQRS (Command Query Responsibility Segregation)

**Separates read and write operations.**

**Why CQRS?**

- Clear separation of concerns
- Can optimize reads and writes independently
- Can scale read and write operations separately
- Easier to add features like caching, read replicas

**Implementation:**

- **Commands**: `CreateProductCommand`, `UpdateProductCommand`, `DeleteProductCommand`
- **Queries**: `GetProductByIdQuery`, `GetAllProductsQuery`
- **MediatR**: Routes commands/queries to appropriate handlers

**Example:**

```csharp
// Command (write operation)
public class CreateProductCommand : IRequest<ProductDto> { ... }
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto> { ... }

// Query (read operation)
public class GetProductByIdQuery : IRequest<ProductDto?> { ... }
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?> { ... }
```

### 2. Repository Pattern

**Abstraction over data access.**

**Why Repository Pattern?**

- Hides data access complexity
- Makes code testable (can mock repositories)
- Allows switching data access technologies
- Centralizes data access logic

**Implementation:**

- Interface in Domain layer: `IProductRepository`
- Implementation in Infrastructure layer: `ProductRepository`

**Example:**

```csharp
// Domain defines interface
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    void Add(Product product);
}

// Infrastructure implements it
public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    // Implementation using EF Core
}
```

### 3. Unit of Work Pattern

**Manages transactions across multiple repositories.**

**Why Unit of Work?**

- Ensures data consistency (all or nothing)
- Reduces database round trips
- Provides single point to commit changes
- Coordinates multiple repositories

**Implementation:**

- Interface: `IUnitOfWork` with `SaveChangesAsync()`
- Implementation: `UnitOfWork` coordinates repositories and DbContext

**Example:**

```csharp
// Multiple operations in one transaction
_unitOfWork.ProductRepository.Add(product);
_unitOfWork.OrderRepository.Add(order);
await _unitOfWork.SaveChangesAsync(); // Single transaction commits both
```

### 4. Value Objects

**Objects defined by their attributes, not identity.**

**Why Value Objects?**

- Encapsulate business rules (e.g., price must be positive)
- Type safety (prevents mixing up different values)
- Immutability (once created, cannot be changed)
- Self-documenting code

**Example:**

```csharp
// Value object with business rules
public class Price : IEquatable<Price>
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Price(decimal amount, string currency = "USD")
    {
        if (amount < 0) throw new ArgumentException("Price cannot be negative");
        // ...
    }
}
```

## 🛠️ Technology Stack

- **.NET 8.0**: Latest stable .NET framework
- **ASP.NET Core Web API**: RESTful API framework
- **Entity Framework Core 8.0**: ORM for database access
- **SQLite**: Lightweight database (easy to set up, no server required)
- **MediatR**: In-process messaging for CQRS
- **FluentValidation**: Fluent validation library
- **Swagger/OpenAPI**: API documentation

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or Rider

### Setup

1. **Clone or navigate to the project directory**

   ```bash
   cd CleanArchitectureDemo
   ```

2. **Restore packages**

   ```bash
   dotnet restore
   ```

3. **Build the solution**

   ```bash
   dotnet build
   ```

4. **Run the API**

   ```bash
   cd CleanArchitectureDemo.API
   dotnet run
   ```

5. **Access Swagger UI**
   - Navigate to: `https://localhost:5001/swagger` (or the port shown in console)
   - The database is automatically created on first run

### Database

- SQLite database file: `CleanArchitectureDemo.db` (created automatically)
- **Database Seeder**: The database is automatically seeded with 8 sample products on first run
  - Includes products like Laptop, Mouse, Keyboard, Monitor, etc.
  - You can immediately test GET endpoints without creating products first
  - Seeder checks for existing data to avoid duplicates
- For production, use EF Core migrations:
  ```bash
  dotnet ef migrations add InitialCreate --project CleanArchitectureDemo.Infrastructure --startup-project CleanArchitectureDemo.API
  dotnet ef database update --project CleanArchitectureDemo.Infrastructure --startup-project CleanArchitectureDemo.API
  ```

## 📡 API Endpoints

### Products

| Method | Endpoint                     | Description                               |
| ------ | ---------------------------- | ----------------------------------------- |
| GET    | `/api/products`              | Get all products (full detail)            |
| GET    | `/api/products/{id}`         | Get product by ID (full detail)           |
| GET    | `/api/products/summary`      | Get all products (summary fields only)    |
| GET    | `/api/products/{id}/summary` | Get product by ID (summary fields only)   |
| POST   | `/api/products`              | Create a new product                      |
| PUT    | `/api/products/{id}`         | Update a product                          |
| DELETE | `/api/products/{id}`         | Delete a product                          |

### Example Request (Create Product)

```http
POST /api/products
Content-Type: application/json

{
  "name": "Laptop",
  "description": "High-performance laptop",
  "priceAmount": 999.99,
  "currency": "USD",
  "stockQuantity": 10
}
```

### Example Response

```json
{
  "id": 1,
  "name": "Laptop",
  "description": "High-performance laptop",
  "priceAmount": 999.99,
  "currency": "USD",
  "stockQuantity": 10,
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": null
}
```

## 💡 Key Concepts Explained

### Why Clean Architecture?

1. **Independence**: Business logic doesn't depend on frameworks or databases
2. **Testability**: Easy to test business logic without infrastructure
3. **Flexibility**: Can change frameworks without affecting business logic
4. **Maintainability**: Clear separation makes code easier to understand and modify

### Why CQRS?

1. **Separation**: Clear distinction between reads and writes
2. **Scalability**: Can scale reads and writes independently
3. **Optimization**: Can optimize each side differently (caching, denormalization)
4. **Simplicity**: Each handler has a single, clear responsibility

### Why Repository Pattern?

1. **Abstraction**: Hides data access complexity
2. **Testability**: Can mock repositories for unit testing
3. **Flexibility**: Can switch from EF Core to Dapper, MongoDB, etc.
4. **Centralization**: All data access logic in one place

### Why Unit of Work?

1. **Consistency**: Ensures all changes succeed or fail together
2. **Performance**: Single database transaction for multiple operations
3. **Simplicity**: Don't need to manage transactions manually
4. **Coordination**: Multiple repositories work together seamlessly

### How SOLID Principles Are Applied

1. **SRP**: Each class has one clear responsibility
2. **OCP**: New features added via extension, not modification
3. **LSP**: Implementations are substitutable
4. **ISP**: Interfaces are focused and specific
5. **DIP**: Depend on abstractions, not concretions

## 🧪 Testing (Future Enhancement)

While this project focuses on architecture, you can add:

- **Unit Tests**: Test handlers, entities, value objects
- **Integration Tests**: Test API endpoints
- **Repository Tests**: Test with in-memory database

## 📝 Notes

- This is a **learning project**, not production-ready code
- Focus is on **architecture and patterns**, not features
- Code is **heavily commented** for educational purposes
- Database uses `EnsureCreated()` for simplicity; use migrations in production

## 🤝 Contributing

This is a learning project. Feel free to:

- Study the code
- Experiment with modifications
- Add new features following the same patterns
- Use it as a reference for your own projects

## 📄 License

This project is for educational purposes.

---

**Built with ❤️ for learning Clean Architecture and SOLID principles**
