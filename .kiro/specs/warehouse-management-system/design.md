# Design Document - Hệ Thống Quản Lý Kho

## Overview

Hệ thống quản lý kho là một ứng dụng web ASP.NET Core MVC sử dụng kiến trúc MVC (Model-View-Controller) với Couchbase NoSQL database. Hệ thống được thiết kế để quản lý toàn bộ quy trình kinh doanh của cửa hàng bán lẻ, từ quản lý sản phẩm, tồn kho, đơn hàng đến báo cáo thống kê.

### Technology Stack
- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: Couchbase NoSQL
- **Authentication**: Session-based authentication
- **Frontend**: Razor Views, Bootstrap, jQuery
- **Language**: C# 12

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                        Presentation Layer                    │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │  Controllers │  │ Razor Views  │  │   wwwroot    │      │
│  │              │  │              │  │  (CSS/JS)    │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                       Business Logic Layer                   │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │   Services   │  │  Middleware  │  │   Helpers    │      │
│  │              │  │ (Auth/Error) │  │              │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
┌─────────────────────────────────────────────────────────────┐
│                         Data Layer                           │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐      │
│  │    Models    │  │  Couchbase   │  │  JSON Files  │      │
│  │              │  │   Cluster    │  │   (Backup)   │      │
│  └──────────────┘  └──────────────┘  └──────────────┘      │
└─────────────────────────────────────────────────────────────┘
```

### Folder Structure

```
QLKho/
├── Controllers/          # MVC Controllers
├── Models/              # Data models
├── Services/            # Business logic services
├── Views/               # Razor views
├── wwwroot/             # Static files (CSS, JS, images)
├── Middleware/          # Custom middleware (Auth, Error handling)
├── Helpers/             # Utility classes
├── Backups/             # Backup files storage
└── Program.cs           # Application entry point
```

## Components and Interfaces

### 1. Models

#### Existing Models (Already Implemented)
- `Product`: Sản phẩm với giá nhập/bán
- `Category`: Danh mục sản phẩm
- `Stock`: Tồn kho
- `Supplier`: Nhà cung cấp
- `Order`: Đơn hàng
- `User`: Thông tin người dùng
- `Account`: Tài khoản đăng nhập
- `Import`: Phiếu nhập kho

#### New Models to Add

**OrderItem.cs** (Cần tạo mới)
```csharp
public class OrderItem
{
    public string id { get; set; }
    public string orderId { get; set; }
    public string productId { get; set; }
    public int quantity { get; set; }
    public int price { get; set; }
}
```

**PriceHistory.cs** (Cần tạo mới - để lưu lịch sử giá)
```csharp
public class PriceHistory
{
    public string id { get; set; }
    public string productId { get; set; }
    public int oldImportPrice { get; set; }
    public int newImportPrice { get; set; }
    public int oldSellPrice { get; set; }
    public int newSellPrice { get; set; }
    public DateTime changedDate { get; set; }
    public string changedBy { get; set; }
}
```

**StockHistory.cs** (Cần tạo mới - để lưu lịch sử tồn kho)
```csharp
public class StockHistory
{
    public string id { get; set; }
    public string productId { get; set; }
    public string transactionType { get; set; } // "import", "export", "order"
    public int quantityChange { get; set; }
    public int quantityBefore { get; set; }
    public int quantityAfter { get; set; }
    public string referenceId { get; set; } // orderId or importId
    public DateTime transactionDate { get; set; }
}
```

**BackupInfo.cs** (Cần tạo mới)
```csharp
public class BackupInfo
{
    public string fileName { get; set; }
    public DateTime createdDate { get; set; }
    public long fileSize { get; set; }
}
```

#### Model Updates

**Order.cs** (Cần thêm trường)
```csharp
public class Order
{
    public string id { get; set; }
    public string orderId { get; set; }
    public string userId { get; set; }
    public DateTime orderDate { get; set; }
    public int total { get; set; }
    public string paymentMethod { get; set; }
    public string status { get; set; } // "paid" hoặc "unpaid" - CẦN THÊM
}
```

### 2. Services Layer

#### Existing Services (Cần hoàn thiện)

**ProductService.cs**
- ✅ GetAll(keyword, categoryId) - Đã có
- ✅ GetById(id) - Đã có
- ✅ Create(product) - Đã có
- ✅ Update(product) - Đã có
- ✅ Delete(id) - Đã có
- ❌ SavePriceHistory(priceHistory) - CẦN THÊM
- ❌ GetPriceHistory(productId) - CẦN THÊM

**StockService.cs**
- ✅ GetAll() - Đã có
- ❌ GetByWarehouse(warehouse) - CẦN THÊM
- ❌ GetLowStock(threshold) - CẦN THÊM
- ❌ UpdateStock(productId, quantityChange, transactionType, referenceId) - CẦN THÊM
- ❌ GetStockHistory(productId) - CẦN THÊM
- ❌ GetByProductId(productId) - CẦN THÊM

**OrderService.cs**
- ✅ GetAll() - Đã có
- ❌ GetById(orderId) - CẦN THÊM
- ❌ Create(order, orderItems) - CẦN THÊM
- ❌ UpdateStatus(orderId, status) - CẦN THÊM
- ❌ GetOrderItems(orderId) - CẦN THÊM

**CategoryService.cs** (Cần kiểm tra và hoàn thiện)
- GetAll()
- GetById(id)
- Create(category)
- Update(category)
- Delete(id)
- GetProductCount(categoryId)

**SupplierService.cs** (Cần kiểm tra và hoàn thiện)
- GetAll()
- GetById(id)
- Create(supplier)
- Update(supplier)
- Delete(id)
- GetProductCount(supplierId)

**ImportService.cs** (Cần kiểm tra và hoàn thiện)
- GetAll()
- GetById(id)
- Create(import)
- GetByDateRange(startDate, endDate)
- GetTotalCost(startDate, endDate)

**AccountService.cs** (Cần kiểm tra và hoàn thiện)
- Login(username, password)
- GetAll()
- Create(account, user)
- Update(account)
- DeactivateAccount(accountId)

**UserService.cs** (Cần kiểm tra và hoàn thiện)
- GetAll()
- GetById(userId)
- GetByAccountId(accountId)

#### New Services to Create

**ReportService.cs** (Cần tạo mới)
```csharp
public class ReportService
{
    // Doanh thu
    Task<decimal> GetRevenue(DateTime startDate, DateTime endDate);
    Task<List<DailyRevenue>> GetDailyRevenue(DateTime startDate, DateTime endDate);
    Task<List<MonthlyRevenue>> GetMonthlyRevenue(int year);
    
    // Sản phẩm bán chạy
    Task<List<TopProduct>> GetTopSellingProducts(int top, DateTime? startDate, DateTime? endDate);
    
    // Tồn kho thấp
    Task<List<LowStockProduct>> GetLowStockProducts(int threshold);
    
    // Chi phí nhập hàng
    Task<decimal> GetImportCost(DateTime startDate, DateTime endDate);
}
```

**BackupService.cs** (Cần tạo mới)
```csharp
public class BackupService
{
    Task<string> CreateBackup();
    Task<List<BackupInfo>> GetBackupList();
    Task<bool> RestoreBackup(string fileName);
    Task<bool> DeleteBackup(string fileName);
    Task<byte[]> DownloadBackup(string fileName);
}
```

### 3. Controllers

#### Existing Controllers (Cần hoàn thiện)

**ProductController.cs**
- Index(keyword, categoryId) - Danh sách sản phẩm
- Create() - Form thêm sản phẩm
- Create(product) [POST] - Xử lý thêm
- Edit(id) - Form sửa
- Edit(product) [POST] - Xử lý sửa
- Delete(id) - Xóa sản phẩm
- PriceHistory(productId) - Xem lịch sử giá

**StockController.cs**
- Index(warehouse) - Danh sách tồn kho
- Import() - Form nhập kho
- Import(import) [POST] - Xử lý nhập kho
- Export() - Form xuất kho
- Export(export) [POST] - Xử lý xuất kho
- History(productId) - Lịch sử tồn kho
- LowStock() - Cảnh báo tồn kho thấp

**OrderController.cs**
- Index() - Danh sách đơn hàng
- Create() - Form tạo đơn
- Create(order, orderItems) [POST] - Xử lý tạo đơn
- Details(orderId) - Chi tiết đơn hàng
- UpdateStatus(orderId, status) [POST] - Cập nhật trạng thái

**CategoryController.cs**
- Index() - Danh sách danh mục
- Create() - Form thêm
- Create(category) [POST]
- Edit(id)
- Edit(category) [POST]
- Delete(id)

**SupplierController.cs**
- Index() - Danh sách nhà cung cấp
- Create()
- Create(supplier) [POST]
- Edit(id)
- Edit(supplier) [POST]
- Delete(id)

**AccountController.cs**
- Login() - Trang đăng nhập
- Login(username, password) [POST]
- Logout()

**AccountManageController.cs**
- Index() - Danh sách tài khoản
- Create()
- Create(account, user) [POST]
- Deactivate(accountId)

**ImportController.cs**
- Index() - Danh sách phiếu nhập
- Details(importId) - Chi tiết phiếu nhập

#### New Controllers to Create

**ReportController.cs** (Cần tạo mới)
- Revenue() - Báo cáo doanh thu
- TopProducts() - Sản phẩm bán chạy
- LowStock() - Tồn kho thấp
- ImportCost() - Chi phí nhập hàng

**BackupController.cs** (Cần tạo mới)
- Index() - Danh sách backup
- Create() [POST] - Tạo backup
- Restore(fileName) [POST] - Khôi phục
- Download(fileName) - Tải backup
- Delete(fileName) [POST] - Xóa backup

### 4. Middleware

**AuthorizationMiddleware.cs** (Cần tạo mới)
- Kiểm tra session
- Kiểm tra quyền truy cập theo role
- Redirect về login nếu chưa đăng nhập
- Hiển thị lỗi 403 nếu không có quyền

### 5. Helpers

**IdGenerator.cs** (Cần tạo mới)
```csharp
public static class IdGenerator
{
    public static string GenerateProductId();
    public static string GenerateCategoryId();
    public static string GenerateSupplierId();
    public static string GenerateOrderId();
    public static string GenerateImportId();
    public static string GenerateStockId();
    public static string GenerateAccountId();
    public static string GenerateUserId();
}
```

**PasswordHelper.cs** (Cần tạo mới)
```csharp
public static class PasswordHelper
{
    public static string HashPassword(string password);
    public static bool VerifyPassword(string password, string hashedPassword);
}
```

## Data Models

### Couchbase Collections

```
shopdb (bucket)
└── _default (scope)
    ├── products
    ├── categories
    ├── stock
    ├── suppliers
    ├── orders
    ├── order_items
    ├── users
    ├── accounts
    ├── imports
    ├── price_history (NEW)
    └── stock_history (NEW)
```

### Data Relationships

```
┌──────────┐       ┌──────────┐       ┌──────────┐
│ Category │◄──────│ Product  │──────►│ Supplier │
└──────────┘       └────┬─────┘       └──────────┘
                        │
                        ▼
                   ┌──────────┐
                   │  Stock   │
                   └──────────┘
                        │
                        ▼
                   ┌──────────────┐
                   │ Stock History│
                   └──────────────┘

┌──────────┐       ┌──────────┐       ┌──────────────┐
│ Account  │──────►│   User   │──────►│    Order     │
└──────────┘       └──────────┘       └──────┬───────┘
                                              │
                                              ▼
                                       ┌──────────────┐
                                       │  Order Item  │
                                       └──────┬───────┘
                                              │
                                              ▼
                                       ┌──────────────┐
                                       │   Product    │
                                       └──────────────┘

┌──────────┐       ┌──────────┐       ┌──────────────┐
│ Supplier │──────►│  Import  │──────►│  Import Item │
└──────────┘       └──────────┘       └──────┬───────┘
                                              │
                                              ▼
                                       ┌──────────────┐
                                       │   Product    │
                                       └──────────────┘
```

## Error Handling

### Error Handling Strategy

1. **Controller Level**
   - Try-catch blocks cho các operations
   - Return appropriate HTTP status codes
   - Display user-friendly error messages

2. **Service Level**
   - Throw custom exceptions với meaningful messages
   - Log errors cho debugging

3. **Global Error Handler**
   - Middleware để catch unhandled exceptions
   - Log errors vào file hoặc database
   - Redirect đến error page

### Custom Exceptions

```csharp
public class InsufficientStockException : Exception
public class DuplicateEntityException : Exception
public class EntityNotFoundException : Exception
public class UnauthorizedException : Exception
```

## Testing Strategy

### Unit Testing
- Test các service methods với mock data
- Test business logic trong services
- Test helper functions

### Integration Testing
- Test controllers với mock services
- Test database operations
- Test authentication và authorization

### Manual Testing
- Test UI/UX flows
- Test các scenarios thực tế
- Test trên nhiều browsers

## Security Considerations

### Authentication
- Session-based authentication
- Password hashing với BCrypt hoặc PBKDF2
- Session timeout sau 30 phút không hoạt động

### Authorization
- Role-based access control (Admin, Cashier)
- Middleware kiểm tra quyền truy cập
- Protect sensitive endpoints

### Data Security
- Validate input data
- Prevent SQL injection (sử dụng parameterized queries)
- Sanitize user input
- HTTPS cho production

### Backup Security
- Chỉ Admin mới có quyền backup/restore
- Backup files được lưu trong thư mục protected
- Validate backup file format trước khi restore

## Performance Considerations

### Database Optimization
- Sử dụng indexes cho các trường thường xuyên query (productId, categoryId, orderId)
- Pagination cho danh sách lớn
- Caching cho dữ liệu ít thay đổi (categories, suppliers)

### Query Optimization
- Sử dụng N1QL queries hiệu quả
- Tránh SELECT * khi không cần thiết
- Sử dụng WHERE clauses để filter data

### Frontend Optimization
- Minify CSS/JS files
- Lazy loading cho images
- Client-side validation để giảm server requests

## Deployment Considerations

### Environment Configuration
- Development: Local Couchbase
- Production: Couchbase Cloud hoặc self-hosted cluster

### Configuration Management
- appsettings.json cho các môi trường khác nhau
- Environment variables cho sensitive data

### Monitoring
- Log application errors
- Monitor database performance
- Track user activities

## Implementation Phases

### Phase 1: Core Features Enhancement
1. Hoàn thiện Product management (price history)
2. Hoàn thiện Stock management (import/export, low stock alert)
3. Hoàn thiện Order management (create order with items, status update)

### Phase 2: Supporting Features
4. Category management (CRUD with validation)
5. Supplier management (CRUD with validation)
6. Account management (create, deactivate)

### Phase 3: Advanced Features
7. Report và Statistics
8. Backup và Restore

### Phase 4: Security & Polish
9. Authorization middleware
10. Error handling
11. UI/UX improvements
12. Testing và bug fixes
