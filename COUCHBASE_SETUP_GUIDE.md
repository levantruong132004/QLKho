# Hướng dẫn Setup Couchbase

## 1. Kiểm tra Couchbase đang chạy
- Mở Couchbase Console: http://localhost:8091
- Đăng nhập với username/password của bạn

## 2. Kiểm tra/Tạo Bucket
```
Bucket name: shopdb
Memory Quota: 256 MB (tối thiểu)
```

## 3. Tạo Collections (QUAN TRỌNG!)
Vào **Buckets** → **shopdb** → **Scopes & Collections** → **_default scope**

Tạo các collections sau:
1. products
2. categories  
3. stock
4. suppliers
5. orders
6. order_items
7. users
8. accounts
9. imports
10. price_history
11. stock_history

## 4. Import dữ liệu mẫu
Sử dụng cbimport hoặc copy từ folder DB/:
- DB/products.json → products collection
- DB/categories.json → categories collection
- DB/stock.json → stock collection
- DB/suppliers.json → suppliers collection
- DB/orders.json → orders collection
- DB/order_items.json → order_items collection
- DB/users.json → users collection
- DB/accounts.json → accounts collection

## 5. Cập nhật password trong CouchbaseConfig.cs
Nếu password Couchbase của bạn không phải "123456", sửa file:
`QLKho/Services/CouchbaseConfig.cs`

Dòng 17:
```csharp
_cluster = await Cluster.ConnectAsync(
    "couchbase://localhost",
    "Administrator",
    "YOUR_PASSWORD_HERE"  // <-- Thay đổi ở đây
);
```

## 6. Test connection
Truy cập: http://localhost:7150/Test

Nếu thấy "Connection Successful" và có số lượng records → OK!
Nếu lỗi → Kiểm tra lại password và bucket name.

## 7. Tạo Primary Index (Nếu cần)
Chạy N1QL queries trong Couchbase Console:

```sql
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`products`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`categories`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`stock`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`suppliers`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`orders`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`order_items`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`users`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`accounts`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`imports`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`price_history`;
CREATE PRIMARY INDEX ON `shopdb`.`_default`.`stock_history`;
```

## 8. Kiểm tra dữ liệu
```sql
SELECT COUNT(*) FROM `shopdb`.`_default`.`products`;
SELECT COUNT(*) FROM `shopdb`.`_default`.`categories`;
SELECT COUNT(*) FROM `shopdb`.`_default`.`stock`;
```

Nếu tất cả đều OK → Hệ thống sẽ hoạt động bình thường!
