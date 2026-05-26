# ShoppingCartApi

A RESTful Shopping Cart API built with **ASP.NET Core 8** and **Entity Framework Core**, featuring JWT authentication with role-based access, product management, and cart operations backed by a MySQL database.

## Tech Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core + Pomelo MySQL Provider
- JWT Bearer Authentication (with Role support)
- Swagger / Swashbuckle for API documentation

## Project Structure

```
ShoppingCartApi/
├── Controllers/
│   ├── AuthController.cs       # Register & login endpoints
│   ├── CartController.cs       # Shopping cart operations
│   └── ProductController.cs    # Product management (admin/user)
├── Data/
│   └── ApplicationDbContext.cs # EF Core DB context
├── Database/
│   └── shoppingcartdb.sql      # SQL schema / seed script
├── Documentation/
│   ├── DocumentaionShoppingcartApi.json  # API JSON spec
│   └── ShoppingCart.ods        # API documentation spreadsheet
├── DTOs/                       # Data Transfer Objects
│   ├── AddToCartDTO.cs
│   ├── LoginDTO.cs
│   └── RegisterDTO.cs
├── Migrations/                 # EF Core migration files
├── Models/
│   ├── CartItems.cs            # Cart item entity
│   ├── Product.cs              # Product entity
│   └── User.cs                 # User entity (with Role)
├── Properties/
│   └── launchSettings.json
├── Services/
│   └── JwtService.cs           # JWT token generation
├── appsettings.json
└── Program.cs
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- MySQL 8.x server running locally or remotely

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd ShoppingCartApi
```

### 2. Configure the database

Update `appsettings.json` with your MySQL connection string and JWT settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=shoppingcartdb;User=root;Password=yourpassword;"
  },
  "Jwt": {
    "Key": "your-secret-key-here",
    "Issuer": "ShoppingCartApi",
    "Audience": "ShoppingCartUsers"
  }
}
```

Alternatively, import the schema directly:

```bash
mysql -u root -p < Database/shoppingcartdb.sql
```

### 3. Apply EF Core migrations

```bash
dotnet ef database update
```

### 4. Run the API

```bash
dotnet run
```

The API will be available at the ports defined in `Properties/launchSettings.json`. Swagger UI is accessible at `/swagger`.

## API Overview

| Group   | Endpoint                            | Auth Required | Role    | Description                  |
|---------|-------------------------------------|:-------------:|---------|------------------------------|
| Auth    | `POST /api/auth/register`           | No            | —       | Register a new user          |
| Auth    | `POST /api/auth/login`              | No            | —       | Login and receive JWT        |
| Product | `GET  /api/product`                 | Yes           | Any     | List all products            |
| Product | `GET  /api/product/{id}`            | Yes           | Any     | Get a single product         |
| Product | `POST /api/product`                 | Yes           | Admin   | Add a new product            |
| Product | `PUT  /api/product/{id}`            | Yes           | Admin   | Update a product             |
| Product | `DELETE /api/product/{id}`          | Yes           | Admin   | Delete a product             |
| Cart    | `GET  /api/cart`                    | Yes           | Any     | View current user's cart     |
| Cart    | `POST /api/cart`                    | Yes           | Any     | Add item to cart             |
| Cart    | `DELETE /api/cart/{id}`             | Yes           | Any     | Remove item from cart        |

## Authentication & Roles

This API uses **JWT Bearer tokens** with role-based authorization. After logging in, include the token in every protected request:

```
Authorization: Bearer <your-token>
```

User roles (e.g. `Admin`, `User`) are embedded in the JWT claims at login. Admin-only endpoints will return `403 Forbidden` for non-admin users.

## License

This project is for educational purposes.