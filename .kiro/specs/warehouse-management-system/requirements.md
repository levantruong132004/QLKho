# Requirements Document - Hệ Thống Quản Lý Kho

## Introduction

Hệ thống quản lý kho (Warehouse Management System) là một ứng dụng web ASP.NET Core MVC được thiết kế để quản lý toàn bộ quy trình kinh doanh của một cửa hàng bán lẻ, bao gồm quản lý sản phẩm, tồn kho, đơn hàng, nhà cung cấp và báo cáo thống kê. Hệ thống sử dụng Couchbase làm cơ sở dữ liệu và hỗ trợ phân quyền người dùng (Admin và Cashier).

## Glossary

- **WMS**: Warehouse Management System - Hệ thống quản lý kho
- **Product**: Sản phẩm - Mặt hàng được quản lý trong kho
- **Category**: Danh mục - Phân loại sản phẩm
- **Stock**: Tồn kho - Số lượng sản phẩm hiện có trong kho
- **Supplier**: Nhà cung cấp - Đơn vị cung cấp sản phẩm
- **Order**: Đơn hàng - Giao dịch bán hàng
- **Import**: Phiếu nhập kho - Giao dịch nhập hàng từ nhà cung cấp
- **Admin**: Quản trị viên - Người dùng có toàn quyền truy cập
- **Cashier**: Thu ngân - Người dùng chỉ quản lý bán hàng và xem sản phẩm
- **Warehouse**: Kho hàng - Địa điểm lưu trữ sản phẩm

## Requirements

### Requirement 1: Quản lý sản phẩm

**User Story:** Là một Admin, tôi muốn quản lý thông tin sản phẩm (thêm, sửa, xóa, tìm kiếm), để có thể duy trì danh mục sản phẩm chính xác và cập nhật.

#### Acceptance Criteria

1. WHEN Admin truy cập trang quản lý sản phẩm, THE WMS SHALL hiển thị danh sách tất cả sản phẩm với thông tin: mã sản phẩm, tên, danh mục, nhà cung cấp, đơn vị, giá nhập, giá bán
2. WHEN Admin nhấn nút "Thêm sản phẩm mới", THE WMS SHALL hiển thị form nhập liệu với các trường: tên sản phẩm, danh mục, nhà cung cấp, đơn vị, giá nhập, giá bán
3. WHEN Admin nhập đầy đủ thông tin sản phẩm và nhấn "Lưu", THE WMS SHALL tạo mã sản phẩm tự động, lưu sản phẩm vào database và hiển thị thông báo thành công
4. WHEN Admin nhấn nút "Sửa" trên một sản phẩm, THE WMS SHALL hiển thị form chỉnh sửa với thông tin hiện tại của sản phẩm
5. WHEN Admin cập nhật thông tin sản phẩm và nhấn "Lưu", THE WMS SHALL cập nhật thông tin trong database và ghi lại lịch sử thay đổi giá
6. WHEN Admin nhấn nút "Xóa" trên một sản phẩm, THE WMS SHALL hiển thị xác nhận và xóa sản phẩm khỏi database nếu Admin xác nhận
7. WHEN Admin nhập từ khóa vào ô tìm kiếm, THE WMS SHALL hiển thị danh sách sản phẩm phù hợp với mã sản phẩm, tên hoặc danh mục
8. WHEN Admin chọn danh mục từ dropdown lọc, THE WMS SHALL hiển thị chỉ các sản phẩm thuộc danh mục đó
9. WHEN Admin xem chi tiết sản phẩm, THE WMS SHALL hiển thị lịch sử cập nhật giá nhập và giá bán của sản phẩm đó

### Requirement 2: Quản lý tồn kho

**User Story:** Là một Admin, tôi muốn theo dõi và quản lý tồn kho sản phẩm, để đảm bảo luôn có đủ hàng hóa và được cảnh báo khi tồn kho thấp.

#### Acceptance Criteria

1. WHEN Admin hoặc Cashier truy cập trang tồn kho, THE WMS SHALL hiển thị danh sách tồn kho theo từng kho với thông tin: sản phẩm, số lượng, kho, ngày cập nhật cuối
2. WHEN Admin chọn một kho cụ thể từ dropdown, THE WMS SHALL hiển thị chỉ tồn kho của kho đó
3. WHEN số lượng tồn kho của một sản phẩm nhỏ hơn hoặc bằng 50, THE WMS SHALL hiển thị cảnh báo màu đỏ hoặc vàng trên dòng sản phẩm đó
4. WHEN Admin truy cập trang nhập kho, THE WMS SHALL hiển thị form tạo phiếu nhập với các trường: nhà cung cấp, ngày nhập, ghi chú
5. WHEN Admin thêm sản phẩm vào phiếu nhập với số lượng và giá nhập, THE WMS SHALL tính tổng tiền phiếu nhập tự động
6. WHEN Admin lưu phiếu nhập kho, THE WMS SHALL tăng số lượng tồn kho tương ứng, cập nhật lastUpdate và lưu phiếu nhập vào database
7. WHEN Admin truy cập trang xuất kho, THE WMS SHALL hiển thị form xuất kho với danh sách sản phẩm và số lượng xuất
8. WHEN Admin lưu phiếu xuất kho, THE WMS SHALL giảm số lượng tồn kho tương ứng và cập nhật lastUpdate
9. WHEN một đơn hàng được tạo và thanh toán, THE WMS SHALL tự động giảm số lượng tồn kho của các sản phẩm trong đơn hàng
10. WHEN Admin xem lịch sử tồn kho của một sản phẩm, THE WMS SHALL hiển thị các giao dịch nhập, xuất và thay đổi số lượng theo thời gian

### Requirement 3: Quản lý danh mục sản phẩm

**User Story:** Là một Admin, tôi muốn quản lý danh mục sản phẩm (thêm, sửa, xóa, xem), để phân loại sản phẩm một cách khoa học và dễ quản lý.

#### Acceptance Criteria

1. WHEN Admin truy cập trang quản lý danh mục, THE WMS SHALL hiển thị danh sách tất cả danh mục với thông tin: mã danh mục, tên, mô tả, số lượng sản phẩm
2. WHEN Admin nhấn nút "Thêm danh mục", THE WMS SHALL hiển thị form nhập liệu với các trường: tên danh mục, mô tả
3. WHEN Admin nhập thông tin và nhấn "Lưu", THE WMS SHALL tạo mã danh mục tự động và lưu vào database
4. WHEN Admin nhấn nút "Sửa" trên một danh mục, THE WMS SHALL hiển thị form chỉnh sửa với thông tin hiện tại
5. WHEN Admin cập nhật thông tin danh mục và nhấn "Lưu", THE WMS SHALL cập nhật thông tin trong database
6. WHEN Admin nhấn nút "Xóa" trên một danh mục có sản phẩm, THE WMS SHALL hiển thị thông báo lỗi và không cho phép xóa
7. WHEN Admin nhấn nút "Xóa" trên một danh mục không có sản phẩm, THE WMS SHALL hiển thị xác nhận và xóa danh mục nếu Admin xác nhận

### Requirement 4: Quản lý nhà cung cấp

**User Story:** Là một Admin, tôi muốn quản lý thông tin nhà cung cấp (thêm, sửa, xóa, xem), để duy trì danh sách đối tác cung cấp hàng hóa.

#### Acceptance Criteria

1. WHEN Admin truy cập trang quản lý nhà cung cấp, THE WMS SHALL hiển thị danh sách tất cả nhà cung cấp với thông tin: mã NCC, tên, liên hệ, địa chỉ
2. WHEN Admin nhấn nút "Thêm nhà cung cấp", THE WMS SHALL hiển thị form nhập liệu với các trường: tên, số điện thoại, địa chỉ
3. WHEN Admin nhập thông tin và nhấn "Lưu", THE WMS SHALL tạo mã nhà cung cấp tự động và lưu vào database
4. WHEN Admin nhấn nút "Sửa" trên một nhà cung cấp, THE WMS SHALL hiển thị form chỉnh sửa với thông tin hiện tại
5. WHEN Admin cập nhật thông tin nhà cung cấp và nhấn "Lưu", THE WMS SHALL cập nhật thông tin trong database
6. WHEN Admin nhấn nút "Xóa" trên một nhà cung cấp có sản phẩm liên kết, THE WMS SHALL hiển thị thông báo lỗi và không cho phép xóa
7. WHEN Admin nhấn nút "Xóa" trên một nhà cung cấp không có sản phẩm, THE WMS SHALL hiển thị xác nhận và xóa nhà cung cấp nếu Admin xác nhận

### Requirement 5: Quản lý đơn hàng

**User Story:** Là một Cashier, tôi muốn tạo và quản lý đơn hàng bán hàng, để ghi nhận các giao dịch bán hàng cho khách hàng.

#### Acceptance Criteria

1. WHEN Cashier hoặc Admin truy cập trang tạo đơn hàng, THE WMS SHALL hiển thị form tạo đơn với danh sách sản phẩm có thể chọn
2. WHEN Cashier tìm kiếm sản phẩm theo tên hoặc mã, THE WMS SHALL hiển thị danh sách sản phẩm phù hợp với giá bán và tồn kho
3. WHEN Cashier thêm sản phẩm vào đơn hàng với số lượng, THE WMS SHALL kiểm tra tồn kho và thêm vào danh sách order_items nếu đủ hàng
4. WHEN Cashier thêm sản phẩm với số lượng vượt quá tồn kho, THE WMS SHALL hiển thị thông báo lỗi và không cho phép thêm
5. WHEN Cashier thay đổi số lượng hoặc xóa sản phẩm trong đơn hàng, THE WMS SHALL cập nhật tổng tiền đơn hàng tự động
6. THE WMS SHALL tính tổng tiền đơn hàng bằng tổng của (số lượng × giá bán) của tất cả sản phẩm trong order_items
7. WHEN Cashier chọn phương thức thanh toán và nhấn "Thanh toán", THE WMS SHALL tạo đơn hàng với trạng thái "paid", giảm tồn kho và lưu vào database
8. WHEN Cashier nhấn "Lưu nháp", THE WMS SHALL tạo đơn hàng với trạng thái "unpaid" và không giảm tồn kho
9. WHEN Admin hoặc Cashier xem danh sách đơn hàng, THE WMS SHALL hiển thị tất cả đơn hàng với thông tin: mã đơn, ngày tạo, tổng tiền, trạng thái, người tạo
10. WHEN Admin cập nhật trạng thái đơn hàng từ "unpaid" sang "paid", THE WMS SHALL giảm tồn kho tương ứng

### Requirement 6: Báo cáo và thống kê

**User Story:** Là một Admin, tôi muốn xem các báo cáo thống kê về doanh thu, sản phẩm bán chạy và tồn kho, để đưa ra quyết định kinh doanh hiệu quả.

#### Acceptance Criteria

1. WHEN Admin truy cập trang báo cáo doanh thu, THE WMS SHALL hiển thị form chọn khoảng thời gian (từ ngày - đến ngày)
2. WHEN Admin chọn khoảng thời gian và nhấn "Xem báo cáo", THE WMS SHALL hiển thị tổng doanh thu, số đơn hàng và biểu đồ doanh thu theo ngày
3. WHEN Admin truy cập báo cáo theo tháng, THE WMS SHALL hiển thị doanh thu từng tháng trong năm với biểu đồ cột
4. WHEN Admin truy cập trang sản phẩm bán chạy, THE WMS SHALL hiển thị top 10 sản phẩm có tổng số lượng bán cao nhất
5. WHEN Admin chọn khoảng thời gian cho báo cáo sản phẩm bán chạy, THE WMS SHALL hiển thị danh sách sản phẩm bán chạy trong khoảng thời gian đó
6. WHEN Admin truy cập trang cảnh báo tồn kho thấp, THE WMS SHALL hiển thị danh sách sản phẩm có số lượng tồn kho nhỏ hơn hoặc bằng 50
7. WHEN Admin truy cập báo cáo chi phí nhập hàng, THE WMS SHALL hiển thị tổng chi phí nhập hàng theo khoảng thời gian được chọn
8. WHEN Admin chọn khoảng thời gian cho báo cáo chi phí, THE WMS SHALL tính tổng tiền từ tất cả phiếu nhập kho trong khoảng thời gian đó

### Requirement 7: Quản lý tài khoản và phân quyền

**User Story:** Là một Admin, tôi muốn quản lý tài khoản người dùng và phân quyền truy cập, để đảm bảo bảo mật và kiểm soát quyền hạn trong hệ thống.

#### Acceptance Criteria

1. WHEN người dùng truy cập trang đăng nhập, THE WMS SHALL hiển thị form đăng nhập với username và password
2. WHEN người dùng nhập thông tin đăng nhập đúng, THE WMS SHALL tạo session và chuyển hướng đến trang chủ tương ứng với role
3. WHEN người dùng nhập thông tin đăng nhập sai, THE WMS SHALL hiển thị thông báo lỗi và không cho phép truy cập
4. WHEN người dùng có role "admin", THE WMS SHALL cho phép truy cập tất cả các chức năng trong hệ thống
5. WHEN người dùng có role "cashier", THE WMS SHALL chỉ cho phép truy cập các chức năng: tạo đơn hàng, xem sản phẩm, xem tồn kho
6. WHEN người dùng có role "cashier" cố gắng truy cập chức năng quản trị, THE WMS SHALL hiển thị thông báo lỗi "Không có quyền truy cập"
7. WHEN Admin truy cập trang quản lý tài khoản, THE WMS SHALL hiển thị danh sách tất cả tài khoản với thông tin: username, role, trạng thái
8. WHEN Admin nhấn nút "Thêm tài khoản", THE WMS SHALL hiển thị form tạo tài khoản với các trường: username, password, role, thông tin người dùng
9. WHEN Admin tạo tài khoản mới, THE WMS SHALL mã hóa password và lưu vào database
10. WHEN Admin vô hiệu hóa một tài khoản, THE WMS SHALL cập nhật trạng thái isActive thành false và không cho phép tài khoản đó đăng nhập
11. WHEN người dùng nhấn nút "Đăng xuất", THE WMS SHALL xóa session và chuyển hướng về trang đăng nhập

### Requirement 8: Backup và Restore dữ liệu

**User Story:** Là một Admin, tôi muốn sao lưu và khôi phục dữ liệu hệ thống, để bảo vệ dữ liệu khỏi mất mát và có thể phục hồi khi cần thiết.

#### Acceptance Criteria

1. WHEN Admin truy cập trang Backup/Restore, THE WMS SHALL hiển thị danh sách các file backup đã tạo với thông tin: tên file, ngày tạo, kích thước
2. WHEN Admin nhấn nút "Tạo Backup", THE WMS SHALL xuất toàn bộ dữ liệu từ tất cả collections (products, categories, stock, suppliers, orders, order_items, users, accounts, imports) ra file JSON
3. WHEN Admin tạo backup, THE WMS SHALL đặt tên file theo định dạng "backup_YYYYMMDD_HHmmss.json" và lưu vào thư mục Backups
4. WHEN Admin nhấn nút "Download" trên một file backup, THE WMS SHALL cho phép tải file backup về máy tính
5. WHEN Admin nhấn nút "Restore" và chọn file backup, THE WMS SHALL hiển thị xác nhận cảnh báo rằng dữ liệu hiện tại sẽ bị ghi đè
6. WHEN Admin xác nhận restore, THE WMS SHALL đọc file backup và ghi đè toàn bộ dữ liệu vào database
7. WHEN quá trình backup hoàn tất, THE WMS SHALL hiển thị thông báo thành công và đường dẫn file backup
8. WHEN quá trình restore hoàn tất, THE WMS SHALL hiển thị thông báo thành công và số lượng bản ghi đã khôi phục cho mỗi collection
9. IF quá trình backup hoặc restore gặp lỗi, THEN THE WMS SHALL hiển thị thông báo lỗi chi tiết và không thay đổi dữ liệu hiện tại
10. WHEN Admin nhấn nút "Xóa" trên một file backup, THE WMS SHALL hiển thị xác nhận và xóa file backup nếu Admin xác nhận
