# Hướng dẫn Debug và Kiểm tra

## Vấn đề đã sửa

### 1. Lỗi "The Key is invalid (Key:)"
**Nguyên nhân**: IdGenerator trả về chuỗi rỗng hoặc null khi:
- Collection chưa tồn tại trong Couchbase
- Query bị lỗi
- Không xử lý trường hợp collection rỗng

**Giải pháp**:
- Thêm try-catch lồng nhau để xử lý lỗi query
- Nếu collection rỗng hoặc không tồn tại, bắt đầu từ ID đầu tiên (001, 01, etc.)
- Fallback về timestamp-based ID nếu kết nối Couchbase thất bại

### 2. Không nhất quán format ID
**Vấn đề**: 
- Import dùng "IMP001" nhưng code tạo "I001"
- Stock dùng "ST001" nhưng code tạo timestamp

**Giải pháp**:
- Sửa `GenerateImportId()` dùng prefix "IMP"
- Sửa `GenerateStockId()` dùng query thay vì timestamp

### 3. Lỗi tạo Stock mới
**Vấn đề**: Gọi `GenerateStockId()` hai lần tạo ra 2 ID khác nhau

**Giải pháp**: Lưu ID vào biến và dùng chung cho cả `id` và `stockId`

## Các bước kiểm tra

### Bước 1: Kiểm tra Couchbase
1. Mở Couchbase Web Console: http://localhost:8091
2. Đăng nhập với username/password đã cấu hình
3. Kiểm tra bucket `shopdb` đã tồn tại
4. Kiểm tra các collection sau đã có dữ liệu:
   - products
   - categories
   - suppliers
   - orders
   - accounts
   - users
   - imports
   - stock
   - stock_history
   - price_history
   - order_items

### Bước 2: Import dữ liệu mẫu (nếu chưa có)
Sử dụng cbimport để import các file JSON trong thư mục DB/:

```bash
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/products.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/categories.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/suppliers.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/orders.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/accounts.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/users.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/imports.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/stock.json -f lines -g %id%
cbimport json -c localhost -u Administrator -p password -b shopdb -d file://DB/order_items.json -f lines -g %id%
```

### Bước 3: Test ID Generator và Couchbase Connection
1. Khởi động ứng dụng
2. Truy cập: `http://localhost:7150/IdTest/Index`
3. Click "Test Generate IDs" để kiểm tra tạo ID
4. Click "Test Couchbase Connection" để kiểm tra kết nối
5. Xem kết quả:
   - Nếu thành công: ID sẽ hiển thị màu xanh
   - Nếu lỗi: Hiển thị màu đỏ với thông báo lỗi

### Bước 4: Kiểm tra Console Log
Khi chạy ứng dụng, kiểm tra console output để xem:
- ID được tạo ra: "Generated ID: XXX for collection YYY"
- Lỗi query: "Query failed for XXX"
- Fallback ID: "Using fallback ID: XXX"
- Lỗi tạo entity: "Error creating XXX: ..."

### Bước 5: Test từng chức năng

#### Test 1: Tạo Danh mục mới
1. Vào menu "Danh mục" > "Thêm danh mục"
2. Nhập tên: "Test Category"
3. Nhập mô tả: "Test Description"
4. Click "Lưu"
5. Kiểm tra ID được tạo (nên là C07, C08, etc.)

#### Test 2: Tạo Nhà cung cấp mới
1. Vào menu "Nhà cung cấp" > "Thêm nhà cung cấp"
2. Nhập thông tin
3. Click "Lưu"
4. Kiểm tra ID được tạo (nên là S09, S10, etc.)

#### Test 3: Tạo Sản phẩm mới
1. Vào menu "Sản phẩm" > "Thêm sản phẩm"
2. Nhập thông tin đầy đủ
3. Chọn danh mục và nhà cung cấp
4. Click "Lưu"
5. Kiểm tra ID được tạo (nên là P011, P012, etc.)

#### Test 4: Tạo Phiếu nhập kho
1. Vào menu "Nhập kho" > "Tạo phiếu nhập"
2. Chọn nhà cung cấp
3. Tìm và thêm sản phẩm
4. Nhập số lượng và giá nhập
5. Click "Tạo phiếu nhập"
6. Kiểm tra ID được tạo (nên là IMP004, IMP005, etc.)

#### Test 5: Xem lịch sử tồn kho
1. Vào menu "Tồn kho"
2. Click vào nút "Lịch sử" của một sản phẩm
3. Kiểm tra hiển thị lịch sử nhập/xuất

## Nếu vẫn gặp lỗi

### Lỗi "The Key is invalid"
- Kiểm tra console log xem ID được tạo ra là gì
- Kiểm tra xem collection có tồn tại trong Couchbase không
- Thử restart ứng dụng

### Lỗi Query
- Kiểm tra kết nối Couchbase
- Kiểm tra bucket và collection name
- Kiểm tra quyền truy cập

### Lỗi khác
- Xem chi tiết stack trace trong console
- Kiểm tra file log (nếu có)
- Gửi screenshot lỗi để được hỗ trợ

## Format ID chuẩn

| Entity | Prefix | Digit Count | Example |
|--------|--------|-------------|---------|
| Product | P | 3 | P001, P002 |
| Category | C | 2 | C01, C02 |
| Supplier | S | 2 | S01, S02 |
| Order | O | 3 | O001, O002 |
| Account | A | 3 | A001, A002 |
| User | U | 3 | U001, U002 |
| Import | IMP | 3 | IMP001, IMP002 |
| Stock | ST | 3 | ST001, ST002 |
| OrderItem | OI | timestamp | OI123456 |
| PriceHistory | PH | timestamp | PH123456 |
| StockHistory | SH | timestamp | SH123456 |
