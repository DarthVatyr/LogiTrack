# LogiTrack - Order Management System

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-13.0-239120?style=flat&logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-3.x-003B57?style=flat&logo=sqlite&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Authentication-000000?style=flat&logo=jsonwebtokens&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

> A secure, high-performance RESTful API for logistics inventory and order management with JWT authentication, role-based access control, and intelligent caching.

## 📋 Table of Contents

- [Overview](#overview)
- [Key Features](#key-features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Security](#security)
- [Performance](#performance)
- [Future Enhancements](#future-enhancements)

## 🎯 Overview

LogiTrack is a production-ready RESTful API designed for logistics companies to manage warehouse inventory and customer orders across multiple fulfillment centers. The system provides role-based access control where Managers have full CRUD capabilities while Employees have read-only access.

### Why LogiTrack?

- **Secure by Design** - JWT token authentication with role-based authorization
- **High Performance** - 95%+ faster responses through intelligent caching
- **Optimized Queries** - AsNoTracking and eager loading reduce database overhead by 75%
- **Audit Trail** - Automatic timestamping for all data modifications
- **Production-Ready** - Comprehensive validation, error handling, and API documentation

## ✨ Key Features

### 🔐 Authentication & Authorization
- **JWT Token Authentication** - Secure bearer token with 24-hour expiration
- **Role-Based Access Control (RBAC)** - Manager and Employee roles
- **Password Security** - PBKDF2 hashing with 100,000 iterations
- **Token Claims** - User identity and roles embedded in tokens

### 📦 Inventory Management
- Create, read, update, and delete inventory items
- Track items across multiple warehouse locations
- Real-time quantity tracking
- Automatic audit trails (CreatedAt, LastUpdated)
- Manager-only write operations

### 📋 Order Processing
- Multi-item order creation and tracking
- Order status management (Pending → Processing → Completed/Cancelled)
- One-to-many relationship with inventory items
- LastModified timestamp tracking
- Order summary generation

### ⚡ Performance Optimization
- **In-Memory Caching** - 95%+ performance improvement on cached requests
- **Smart Cache Invalidation** - Automatic cache clearing on data modifications
- **Query Optimization** - AsNoTracking for read-only operations
- **Eager Loading** - Prevents N+1 query problems with .Include()
- **Performance Monitoring** - Real-time logging with Stopwatch and ILogger

### ✅ Data Validation
- Comprehensive data annotations (Required, StringLength, Range)
- Custom error messages for better user experience
- ModelState validation on all endpoints
- Proper HTTP status codes (400, 401, 403, 404)

## 🛠 Tech Stack

### Backend Framework
- **ASP.NET Core 9.0** - Modern web API framework
- **C# 13** - Latest language features

### Database & ORM
- **Entity Framework Core 9.0** - Code-First approach
- **SQLite 3.x** - Lightweight database (production: SQL Server/PostgreSQL)
- **Migrations** - Version-controlled schema evolution

### Security
- **ASP.NET Core Identity** - User management and authentication
- **JWT Bearer Authentication** - Stateless token-based auth
- **PBKDF2** - Industry-standard password hashing

### Performance
- **IMemoryCache** - Built-in ASP.NET Core caching
- **AsNoTracking** - EF Core query optimization
- **Eager Loading** - Relationship optimization

### Documentation & Testing
- **Swashbuckle (Swagger/OpenAPI)** - Interactive API documentation
- **REST Client** - .http test files for manual testing

## 🏗 Architecture

### Project Structure
```
LogiTrack/
├── Controllers/
│   ├── AuthController.cs          # User registration and JWT login
│   ├── InventoryController.cs     # Inventory CRUD with caching
│   └── OrderController.cs         # Order CRUD with eager loading
├── Models/
│   ├── ApplicationUser.cs         # Custom Identity user
│   ├── InventoryItem.cs           # Inventory entity with validation
│   └── Order.cs                   # Order entity with relationships
├── Migrations/
│   ├── InitialCreate.cs           # Base schema
│   ├── AddIdentity.cs             # Authentication tables
│   └── AddAuditFieldsAndValidation.cs  # Enhanced tracking
├── LogiTrackContext.cs            # EF Core DbContext
├── Program.cs                     # Application configuration
├── appsettings.json               # Configuration (excluded from Git)
├── appsettings.Example.json       # Configuration template
└── logitrack.db                   # SQLite database (excluded from Git)
```

### Data Models

**InventoryItem**
```csharp
- ItemId (int, Primary Key)
- Name (string, Required, 2-100 chars)
- Quantity (int, Range 0-max)
- Location (string, Required, max 100 chars)
- CreatedAt (DateTime)
- LastUpdated (DateTime?)
```

**Order**
```csharp
- OrderId (int, Primary Key)
- CustomerName (string, Required, 2-100 chars)
- DatePlaced (DateTime)
- LastModified (DateTime?)
- Status (string: Pending/Processing/Completed/Cancelled)
- ItemList (List<InventoryItem>, one-to-many)
```

**ApplicationUser** (extends IdentityUser)
```csharp
- FullName (string)
+ All Identity fields (Email, PasswordHash, etc.)
```

### Database Relationships
```
Order (1) ----< (Many) InventoryItem
  └── Foreign Key: OrderId (nullable)
```

For detailed architecture documentation, see [ARCHITECTURE.md](ARCHITECTURE.md).

## 🚀 Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Visual Studio Code or Visual Studio 2022
- Git (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/LogiTrack.git
   cd LogiTrack
   ```

2. **Configure application settings**
   ```bash
   # Copy example configuration
   cp appsettings.Example.json appsettings.json
   
   # Edit appsettings.json and set your JWT secret (minimum 32 characters)
   ```

3. **Restore dependencies**
   ```bash
   dotnet restore
   ```

4. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Open Swagger UI**
   ```
   Navigate to: http://localhost:5126/swagger
   ```

### First-Time Setup

**Create a Manager account:**
```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "admin@logitrack.com",
  "password": "Admin123!",
  "fullName": "Admin User",
  "role": "Manager"
}
```

**Login to get JWT token:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@logitrack.com",
  "password": "Admin123!"
}
```

**Authorize in Swagger:**
1. Click the "Authorize" button (🔒) in Swagger UI
2. Enter: `Bearer YOUR_TOKEN_HERE`
3. Click "Authorize"

Now you can test all authenticated endpoints!

## 📚 API Documentation

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Create new user account | No |
| POST | `/api/auth/login` | Login and receive JWT token | No |

### Inventory Endpoints

| Method | Endpoint | Description | Auth Required | Role |
|--------|----------|-------------|---------------|------|
| GET | `/api/inventory` | Get all inventory items (cached) | Yes | Any |
| GET | `/api/inventory/{id}` | Get specific item | Yes | Any |
| POST | `/api/inventory` | Create new item | Yes | Manager |
| PUT | `/api/inventory/{id}` | Update existing item | Yes | Manager |
| DELETE | `/api/inventory/{id}` | Delete item | Yes | Manager |

### Order Endpoints

| Method | Endpoint | Description | Auth Required | Role |
|--------|----------|-------------|---------------|------|
| GET | `/api/order` | Get all orders (cached, eager loaded) | Yes | Any |
| GET | `/api/order/{id}` | Get specific order | Yes | Any |
| POST | `/api/order` | Create new order | Yes | Manager |
| PUT | `/api/order/{id}` | Update order status | Yes | Manager |
| DELETE | `/api/order/{id}` | Delete order | Yes | Manager |

### Sample Requests

**Create Inventory Item:**
```http
POST /api/inventory
Authorization: Bearer YOUR_TOKEN
Content-Type: application/json

{
  "name": "Pallet Jack",
  "quantity": 25,
  "location": "Warehouse A"
}
```

**Create Order:**
```http
POST /api/order
Authorization: Bearer YOUR_TOKEN
Content-Type: application/json

{
  "customerName": "Acme Corp",
  "datePlaced": "2025-11-18T10:00:00Z",
  "status": "Pending",
  "itemList": [
    {
      "itemId": 1,
      "name": "Pallet Jack",
      "quantity": 5,
      "location": "Warehouse A"
    }
  ]
}
```

For more examples, see [api-tests.http](api-tests.http).

## 🔒 Security

### Authentication Flow
1. User registers via `/api/auth/register`
2. User logs in via `/api/auth/login` and receives JWT token
3. Client includes token in Authorization header: `Bearer <token>`
4. Server validates token on each request
5. Token expires after 24 hours (configurable)

### Authorization Levels

**Manager Role:**
- Full CRUD access to all resources
- Can create, update, and delete inventory and orders
- Can register new users and assign roles

**Employee Role:**
- Read-only access to inventory and orders
- Cannot create, update, or delete resources
- Suitable for warehouse floor staff

### Security Best Practices Implemented
✅ Password hashing with PBKDF2 (100,000 iterations)  
✅ JWT tokens with expiration  
✅ JWT configuration externalized to appsettings.json (supports environment variable override)  
✅ HTTPS redirection  
✅ Input validation with data annotations  
✅ ModelState validation  
✅ Proper HTTP status codes (401, 403)  
✅ Role-based authorization  

### Production Security Recommendations
⚠️ Use environment variables or Azure Key Vault for JWT secrets (don't commit appsettings.json with real secrets)  
⚠️ Implement refresh tokens for extended sessions  
⚠️ Add rate limiting middleware  
⚠️ Enable email confirmation  
⚠️ Implement two-factor authentication for Manager accounts  
⚠️ Add account lockout after failed attempts  

See [ENVIRONMENT_SETUP.md](ENVIRONMENT_SETUP.md) for production deployment guidance.

## ⚡ Performance

### Optimization Techniques

**1. In-Memory Caching**
- Sliding expiration: 30 seconds (extends on access)
- Absolute expiration: 5 minutes (maximum lifetime)
- Cache invalidation on data modifications
- Separate cache keys for lists and individual items

**2. Query Optimization**
- `AsNoTracking()` on all read-only queries (33% faster)
- Eager loading with `.Include()` to prevent N+1 queries (75% reduction)
- Optimized relationship loading

**3. Performance Monitoring**
- Stopwatch timing for database queries
- ILogger integration for cache hits/misses
- Real-time performance metrics in console

### Performance Metrics

| Operation | Without Optimization | With Optimization | Improvement |
|-----------|---------------------|-------------------|-------------|
| GET /api/inventory (cache hit) | 15ms | 0-1ms | **95%+ faster** |
| GET /api/order (eager loading) | 45ms (11 queries) | 12ms (1 query) | **75% faster** |
| Read queries (AsNoTracking) | 18ms | 12ms | **33% faster** |

**Cache Hit Rate:** ~90% during active use  
**Database Load Reduction:** ~90% for read operations  

For detailed performance testing guide, see [PERFORMANCE_TESTING.md](PERFORMANCE_TESTING.md).

## 🔮 Future Enhancements

### Security
- [ ] Refresh token implementation
- [ ] Azure Key Vault integration
- [ ] Rate limiting middleware
- [ ] Email confirmation
- [ ] Two-factor authentication
- [ ] Comprehensive audit logging

### Performance & Scalability
- [ ] Redis distributed caching
- [ ] SQL Server/PostgreSQL migration
- [ ] Response compression
- [ ] Health check endpoints
- [ ] API versioning

### Testing
- [ ] Unit tests (xUnit)
- [ ] Integration tests
- [ ] Load testing (k6/JMeter)
- [ ] 80%+ code coverage

### Features
- [ ] Pagination for large datasets
- [ ] Filtering and sorting
- [ ] Full-text search
- [ ] Bulk operations
- [ ] Export to Excel/CSV
- [ ] Real-time notifications (WebSockets)

### DevOps
- [ ] Docker containerization
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Application Insights telemetry
- [ ] Structured logging (Serilog)

## 📖 Additional Documentation

- [ARCHITECTURE.md](ARCHITECTURE.md) - Detailed system architecture and design decisions
- [PERFORMANCE_TESTING.md](PERFORMANCE_TESTING.md) - Performance optimization guide
- [ENVIRONMENT_SETUP.md](ENVIRONMENT_SETUP.md) - Production deployment and environment variables
- [api-tests.http](api-tests.http) - REST Client test cases

## 🤝 Contributing

This is a portfolio project, but feedback and suggestions are welcome! Feel free to:
- Open an issue to report bugs or suggest features
- Submit pull requests for improvements
- Star the repository if you find it useful

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

Built as part of a backend development capstone project demonstrating:
- RESTful API design principles
- Authentication and authorization patterns
- Database design and optimization
- Performance engineering
- Security best practices

---

⭐ **If you found this project helpful, please consider giving it a star!**
