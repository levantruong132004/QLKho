# Implementation Plan - Hệ Thống Quản Lý Kho

## Phase 1: Core Infrastructure & Models

- [x] 1. Tạo các Models mới và cập nhật Models hiện có


  - Tạo OrderItem.cs model với các thuộc tính: id, orderId, productId, quantity, price
  - Tạo PriceHistory.cs model để lưu lịch sử thay đổi giá sản phẩm
  - Tạo StockHistory.cs model để lưu lịch sử giao dịch tồn kho
  - Tạo BackupInfo.cs model cho thông tin file backup
  - Cập nhật Order.cs thêm thuộc tính status ("paid"/"unpaid")
  - _Requirements: 1.5, 1.9, 2.6, 2.10, 5.7, 8.1_



- [ ] 2. Tạo Helper classes
  - Tạo IdGenerator.cs với các methods generate ID cho tất cả entities (Product, Category, Supplier, Order, Import, Stock, Account, User)

  - Tạo PasswordHelper.cs với methods HashPassword và VerifyPassword sử dụng BCrypt
  - _Requirements: 1.3, 7.9_

- [x] 3. Tạo Authorization Middleware

  - Tạo AuthorizationMiddleware.cs để kiểm tra session và role
  - Implement logic redirect về login nếu chưa đăng nhập
  - Implement logic hiển thị lỗi 403 nếu không có quyền truy cập
  - Đăng ký middleware trong Program.cs
  - _Requirements: 7.1, 7.4, 7.5, 7.6_

## Phase 2: Product Management Enhancement

- [x] 4. Hoàn thiện ProductService


  - Implement SavePriceHistory method để lưu lịch sử khi giá thay đổi
  - Implement GetPriceHistory method để lấy lịch sử giá của sản phẩm
  - Cập nhật Update method để tự động lưu price history khi giá thay đổi
  - Cập nhật Create method để sử dụng IdGenerator
  - _Requirements: 1.5, 1.9_

- [x] 5. Hoàn thiện ProductController



  - Cập nhật Create action để generate productId tự động
  - Cập nhật Edit action để lưu price history khi giá thay đổi
  - Implement PriceHistory action để hiển thị lịch sử giá
  - Thêm validation cho form input (tên không rỗng, giá > 0)
  - _Requirements: 1.2, 1.3, 1.4, 1.5, 1.9_

- [x] 6. Tạo Product Views


  - Cập nhật Index.cshtml với search box và category filter dropdown
  - Cập nhật Create.cshtml với form đầy đủ (category dropdown, supplier dropdown)
  - Cập nhật Edit.cshtml tương tự Create
  - Tạo PriceHistory.cshtml để hiển thị lịch sử giá dạng bảng
  - Thêm confirmation dialog cho Delete action
  - _Requirements: 1.1, 1.2, 1.4, 1.6, 1.7, 1.8, 1.9_

## Phase 3: Stock Management

- [x] 7. Hoàn thiện StockService


  - Implement GetByWarehouse method để lọc tồn kho theo kho
  - Implement GetLowStock method để lấy sản phẩm tồn kho thấp (threshold = 50)
  - Implement UpdateStock method để cập nhật tồn kho và lưu history
  - Implement GetStockHistory method để lấy lịch sử giao dịch
  - Implement GetByProductId method để lấy tồn kho của sản phẩm
  - _Requirements: 2.2, 2.3, 2.6, 2.8, 2.9, 2.10_

- [x] 8. Hoàn thiện ImportService



  - Implement Create method để tạo phiếu nhập và cập nhật tồn kho
  - Implement GetByDateRange method để lấy phiếu nhập theo khoảng thời gian
  - Implement GetTotalCost method để tính tổng chi phí nhập hàng
  - Cập nhật Create để sử dụng IdGenerator và StockService.UpdateStock
  - _Requirements: 2.4, 2.5, 2.6, 6.7, 6.8_



- [ ] 9. Hoàn thiện StockController
  - Cập nhật Index action với warehouse filter dropdown
  - Implement Import GET action để hiển thị form nhập kho
  - Implement Import POST action để xử lý nhập kho và cập nhật stock
  - Implement Export GET action để hiển thị form xuất kho
  - Implement Export POST action để xử lý xuất kho
  - Implement History action để hiển thị lịch sử tồn kho của sản phẩm
  - Implement LowStock action để hiển thị cảnh báo tồn kho thấp



  - _Requirements: 2.1, 2.2, 2.3, 2.4, 2.5, 2.7, 2.8, 2.10_

- [ ] 10. Tạo Stock Views
  - Cập nhật Index.cshtml với warehouse dropdown và highlight tồn kho thấp (màu đỏ/vàng)
  - Tạo Import.cshtml với form chọn supplier, thêm sản phẩm động, tính tổng tiền
  - Tạo Export.cshtml với form chọn sản phẩm và số lượng xuất
  - Tạo History.cshtml để hiển thị lịch sử giao dịch dạng timeline


  - Tạo LowStock.cshtml để hiển thị danh sách cảnh báo
  - _Requirements: 2.1, 2.2, 2.3, 2.4, 2.7, 2.10_

## Phase 4: Order Management

- [x] 11. Hoàn thiện OrderService


  - Implement GetById method để lấy thông tin đơn hàng
  - Implement Create method để tạo đơn hàng và order items, kiểm tra tồn kho
  - Implement UpdateStatus method để cập nhật trạng thái và giảm tồn kho nếu chuyển sang "paid"
  - Implement GetOrderItems method để lấy danh sách sản phẩm trong đơn
  - Cập nhật Create để sử dụng IdGenerator
  - _Requirements: 5.3, 5.4, 5.6, 5.7, 5.8, 5.10_


- [ ] 12. Hoàn thiện OrderController
  - Cập nhật Index action để hiển thị danh sách đơn hàng với thông tin đầy đủ
  - Implement Create GET action để hiển thị form tạo đơn với search sản phẩm
  - Implement Create POST action để xử lý tạo đơn, validate tồn kho, tính tổng tiền
  - Implement Details action để hiển thị chi tiết đơn hàng và order items
  - Implement UpdateStatus POST action để cập nhật trạng thái đơn hàng
  - Thêm logic kiểm tra tồn kho trước khi thêm sản phẩm vào đơn
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6, 5.7, 5.8, 5.9, 5.10_

- [x] 13. Tạo Order Views


  - Cập nhật Index.cshtml với bảng hiển thị đơn hàng, filter theo trạng thái
  - Tạo Create.cshtml với search box sản phẩm, danh sách order items động, tính tổng tự động
  - Tạo Details.cshtml để hiển thị thông tin đơn hàng và danh sách sản phẩm
  - Thêm JavaScript để xử lý thêm/xóa sản phẩm động và tính tổng tiền
  - Thêm validation hiển thị lỗi khi tồn kho không đủ
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5, 5.6, 5.9_

## Phase 5: Category & Supplier Management

- [x] 14. Hoàn thiện CategoryService


  - Implement GetProductCount method để đếm số sản phẩm trong danh mục
  - Cập nhật Delete method để kiểm tra có sản phẩm trước khi xóa
  - Cập nhật Create method để sử dụng IdGenerator
  - _Requirements: 3.1, 3.6, 3.7_

- [x] 15. Hoàn thiện CategoryController


  - Implement Index action để hiển thị danh sách danh mục với số lượng sản phẩm
  - Implement Create GET/POST actions với validation
  - Implement Edit GET/POST actions
  - Implement Delete action với kiểm tra sản phẩm liên kết
  - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5, 3.6, 3.7_

- [x] 16. Tạo Category Views


  - Tạo Index.cshtml với bảng hiển thị danh mục và số lượng sản phẩm
  - Tạo Create.cshtml với form nhập tên và mô tả
  - Tạo Edit.cshtml tương tự Create
  - Thêm confirmation dialog cho Delete với cảnh báo nếu có sản phẩm
  - _Requirements: 3.1, 3.2, 3.4, 3.6, 3.7_

- [x] 17. Hoàn thiện SupplierService



  - Implement GetProductCount method để đếm số sản phẩm của nhà cung cấp
  - Cập nhật Delete method để kiểm tra có sản phẩm trước khi xóa
  - Cập nhật Create method để sử dụng IdGenerator
  - _Requirements: 4.1, 4.6, 4.7_


- [x] 18. Hoàn thiện SupplierController

  - Implement Index action để hiển thị danh sách nhà cung cấp
  - Implement Create GET/POST actions với validation
  - Implement Edit GET/POST actions
  - Implement Delete action với kiểm tra sản phẩm liên kết
  - _Requirements: 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7_


- [x] 19. Tạo Supplier Views


  - Tạo Index.cshtml với bảng hiển thị nhà cung cấp
  - Tạo Create.cshtml với form nhập thông tin nhà cung cấp
  - Tạo Edit.cshtml tương tự Create
  - Thêm confirmation dialog cho Delete với cảnh báo nếu có sản phẩm
  - _Requirements: 4.1, 4.2, 4.4, 4.6, 4.7_

## Phase 6: Account Management




- [ ] 20. Hoàn thiện AccountService
  - Implement Login method với password verification
  - Implement GetAll method để lấy danh sách tài khoản


  - Implement Create method để tạo account và user, hash password
  - Implement DeactivateAccount method để vô hiệu hóa tài khoản
  - _Requirements: 7.2, 7.3, 7.7, 7.8, 7.9, 7.10_

- [x] 21. Hoàn thiện AccountController


  - Cập nhật Login GET action để hiển thị form đăng nhập
  - Cập nhật Login POST action để xác thực và tạo session
  - Implement Logout action để xóa session
  - Thêm logic redirect theo role sau khi đăng nhập
  - _Requirements: 7.1, 7.2, 7.3, 7.4, 7.11_



- [ ] 22. Hoàn thiện AccountManageController
  - Implement Index action để hiển thị danh sách tài khoản (chỉ Admin)
  - Implement Create GET action để hiển thị form tạo tài khoản
  - Implement Create POST action để tạo account và user mới
  - Implement Deactivate POST action để vô hiệu hóa tài khoản
  - Thêm authorization check cho tất cả actions
  - _Requirements: 7.7, 7.8, 7.9, 7.10_



- [ ] 23. Tạo Account Views
  - Cập nhật Login.cshtml với form đăng nhập đẹp
  - Tạo Index.cshtml (AccountManage) với bảng danh sách tài khoản
  - Tạo Create.cshtml với form tạo tài khoản và thông tin user
  - Thêm hiển thị thông báo lỗi khi đăng nhập sai
  - _Requirements: 7.1, 7.2, 7.3, 7.7, 7.8_



## Phase 7: Reports & Statistics

- [ ] 24. Tạo ReportService
  - Implement GetRevenue method để tính tổng doanh thu theo khoảng thời gian
  - Implement GetDailyRevenue method để lấy doanh thu theo từng ngày


  - Implement GetMonthlyRevenue method để lấy doanh thu theo tháng trong năm
  - Implement GetTopSellingProducts method để lấy top sản phẩm bán chạy
  - Implement GetLowStockProducts method để lấy sản phẩm tồn kho thấp
  - Implement GetImportCost method để tính tổng chi phí nhập hàng
  - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6, 6.7, 6.8_

- [ ] 25. Tạo ReportController
  - Implement Revenue action để hiển thị báo cáo doanh thu với date range picker


  - Implement TopProducts action để hiển thị top sản phẩm bán chạy
  - Implement LowStock action để hiển thị cảnh báo tồn kho thấp
  - Implement ImportCost action để hiển thị báo cáo chi phí nhập hàng
  - Thêm authorization check (chỉ Admin)
  - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6, 6.7, 6.8_

- [x] 26. Tạo Report Views


  - Tạo Revenue.cshtml với date range picker, hiển thị tổng doanh thu và biểu đồ
  - Tạo TopProducts.cshtml với bảng top sản phẩm và biểu đồ
  - Tạo LowStock.cshtml với bảng cảnh báo tồn kho thấp
  - Tạo ImportCost.cshtml với date range picker và hiển thị tổng chi phí
  - Thêm Chart.js hoặc thư viện tương tự để vẽ biểu đồ
  - _Requirements: 6.1, 6.2, 6.3, 6.4, 6.5, 6.6, 6.7, 6.8_



## Phase 8: Backup & Restore

- [ ] 27. Tạo BackupService
  - Implement CreateBackup method để xuất toàn bộ dữ liệu ra file JSON
  - Implement GetBackupList method để lấy danh sách file backup trong thư mục Backups
  - Implement RestoreBackup method để đọc file và ghi đè dữ liệu vào database
  - Implement DeleteBackup method để xóa file backup
  - Implement DownloadBackup method để đọc file backup thành byte array

  - Tạo thư mục Backups nếu chưa tồn tại
  - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7, 8.8, 8.9, 8.10_

- [ ] 28. Tạo BackupController
  - Implement Index action để hiển thị danh sách file backup
  - Implement Create POST action để tạo backup mới

  - Implement Restore POST action để khôi phục từ file backup
  - Implement Download action để tải file backup
  - Implement Delete POST action để xóa file backup
  - Thêm authorization check (chỉ Admin)
  - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7, 8.8, 8.9, 8.10_



- [ ] 29. Tạo Backup Views
  - Tạo Index.cshtml với bảng danh sách file backup (tên, ngày tạo, kích thước)
  - Thêm nút "Tạo Backup" với loading indicator
  - Thêm nút "Download", "Restore", "Delete" cho mỗi file
  - Thêm confirmation dialog cho Restore và Delete với cảnh báo rõ ràng
  - Hiển thị thông báo thành công/lỗi sau mỗi thao tác
  - _Requirements: 8.1, 8.2, 8.3, 8.4, 8.5, 8.6, 8.7, 8.8, 8.9, 8.10_

## Phase 9: UI/UX Improvements & Testing

- [ ] 30. Cải thiện Layout và Navigation
  - Cập nhật _Layout.cshtml với menu navigation đầy đủ
  - Thêm menu khác nhau cho Admin và Cashier
  - Thêm hiển thị tên user và role trên header
  - Thêm breadcrumb navigation
  - Cải thiện responsive design cho mobile

- [ ] 31. Thêm Client-side Validation
  - Thêm jQuery validation cho tất cả forms
  - Thêm validation messages tiếng Việt
  - Thêm real-time validation feedback
  - Thêm số lượng tồn kho hiển thị khi chọn sản phẩm trong order

- [ ] 32. Thêm Notifications và Feedback
  - Implement toast notifications cho success/error messages
  - Thêm loading indicators cho các thao tác async
  - Thêm confirmation dialogs cho các thao tác quan trọng (delete, restore)
  - Thêm progress bar cho backup/restore

- [ ]* 33. Testing và Bug Fixes
  - Test tất cả CRUD operations cho mỗi module
  - Test authorization cho Admin và Cashier roles
  - Test edge cases (tồn kho không đủ, xóa entity có liên kết, etc.)
  - Test backup và restore với dữ liệu lớn
  - Fix các bugs phát hiện trong quá trình test
