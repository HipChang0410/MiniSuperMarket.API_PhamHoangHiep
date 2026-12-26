
- **Sinh viên thực hiện:** Phạm Hoàng Hiệp
- MSSV:2124110234
- **Môn học:** Lập trình Ứng dụng .NET Core (ASP.NET Core Web API & WinForms Client)


1. **MiniSupermarket.API**: Backend RESTful Web API, quản lý dữ liệu In-Memory và tích hợp Swagger UI.
   - `Models`: `Category.cs`, `Customer.cs`
   - `Controllers`: `CategoriesController.cs`, `CustomersController.cs`
2. **MiniSupermarket.WinForms**: Ứng dụng Desktop Windows Forms tiêu thụ dữ liệu từ API qua `HttpClient` và `System.Net.Http.Json`.
   - `FormCategoryManagement`: Giao diện CRUD & tìm kiếm danh mục nhóm hàng.
   - `FormCustomerManagement`: Giao diện CRUD & tìm kiếm khách hàng thân thiết.


1. Mở file `Mini-SuperMarket-PhamHoangHiep.slnx` bằng Visual Studio.
2. Chuột phải vào Solution -> **Configure Startup Projects...** -> chọn **Multiple startup projects**, đặt **Start** cho cả 2 project.
3. Nhấn **F5** để chạy đồng thời Web API (`https://localhost:7066/swagger/index.html`) và ứng dụng WinForms.
# MiniSupermarket (Chương 2)

Bài tập thực hành môn học gồm Backend REST API (`MiniSupermarket.API`) và ứng dụng Desktop (`MiniSupermarket.WinForms`) tích hợp xác thực JWT và phân quyền theo vai trò.

## Tài khoản đăng nhập (Test)
| Tài khoản | Mật khẩu | Vai trò (Role) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền (Xem, Thêm, Sửa, Xóa) |
| `cashier` | `123456` | `Cashier` | Xem, Thêm, Sửa (Ẩn nút Xóa, API chặn `403`) |

## Chức năng chính đã hoàn thiện
* **Backend (`MiniSupermarket.API`):**
  * Xác thực JWT qua `POST /api/auth/login` (`AuthController`).
  * Cấu hình nút `Authorize` trên Swagger UI.
  * Bảo vệ `[Authorize]` cho `CategoriesController` và `CustomersController`, phân quyền `[Authorize(Roles = "Admin")]` cho API `DELETE`.
  * Kiểm tra dữ liệu đầu vào (Data Annotations Validation) cho model `Customer`.
* **Client (`MiniSupermarket.WinForms`):**
  * Đăng nhập qua `FormLogin`, lưu Token và Role vào `SessionManager`.
  * Đính kèm Bearer Token tự động khi gọi API (`GetAuthenticatedClient()`).
  * Phân quyền giao diện: tự động ẩn nút **Xóa** nếu không phải quyền `Admin`.

## Cách chạy dự án
1. Mở file `.sln` bằng Visual Studio.
2. Chuột phải vào **Solution** -> **Configure Startup Projects...** -> chọn **Multiple startup projects**.
3. Chỉnh cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**.
4. Nhấn **F5** để khởi chạy và đăng nhập bằng tài khoản test ở trên.
---

## Buổi 3: Tích hợp SQL Server & Entity Framework Core (Code-First)

### Nội dung đã hoàn thiện
* **Database & EF Core:**
  * Cài đặt các gói NuGet EF Core phiên bản .NET 8 (`SqlServer`, `Tools`, `Design`).
  * Cập nhật các Model (`Category`, `Customer`, bổ sung `Product`) kèm Data Annotations, ánh xạ `[Table]` và khóa ngoại.
  * Tạo `SupermarketDbContext` kèm dữ liệu mẫu (`HasData`) cho `Categories` (5 dòng) và `Customers` (3 dòng).
  * Chạy Migration (`InitialCreateDatabase`) và `Update-Database` tạo cơ sở dữ liệu `PhamHoangHiepMiniSupermarketDb` trên SQL Server.
* **Backend (`MiniSupermarket.API`):**
  * Chuyển đổi `CategoriesController` và `CustomersController` sang truy vấn EF Core bất đồng bộ (`async/await`).
  * Duy trì xác thực JWT (`[Authorize]`) và phân quyền `[Authorize(Roles = "Admin")]` cho thao tác `DELETE`.
* **Client (`MiniSupermarket.WinForms`):**
  * Tối ưu `Program.cs` và `FormLogin.cs` để sau khi đăng nhập sẽ mở Menu chọn chức năng rõ ràng giữa **Quản lý Nhóm hàng (Categories)** và **Quản lý Khách hàng (Customers)**.
  * Đồng bộ dữ liệu CRUD bền vững với SQL Server qua REST API.
---

## Buổi 4: Kiến trúc Shell & Điều hướng Phân quyền (Pure Food - Tiệm Thực phẩm Hữu cơ)

### Nội dung đã hoàn thiện
* **Bộ nhận diện đề tài:** Tùy biến giao diện sang **PURE FOOD - Organic Store** với bảng màu xanh lá hữu cơ dịu mắt (`#1B4332`, `#40916C`, `#F5F9F6`).
* **Kiến trúc Single-Form Workspace (`FormMainShell`):**
  * Thiết lập bố cục 3 phân vùng chuẩn Docking (`panelSidebar` - Left, `panelTopHeader` - Top, `panelMainContent` - Fill).
  * Cài đặt hàm `OpenChildForm()` nhúng động Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), quản lý vòng đời bộ nhớ (`_activeForm?.Close()`), đồng bộ tiêu đề Breadcrumb và Highlight nút menu đang chọn.
* **Các Form con nghiệp vụ:**
  * `FormPOS`: Quét mã vạch Barcode (`Enter`), tự tính tiền thừa, phím tắt `F2`, `F3`, `F9`, `Esc`.
  * `FormProductManagement`: Quản lý sản phẩm & tồn kho, đổ danh mục từ API vào `ComboBox`.
  * `FormCategoryManagement` & `FormCustomerManagement`: Kế thừa từ Buổi 3.
  * `FormUserManagement`: Quản trị tài khoản nhân viên dành riêng cho `Admin`.
  * `FormQuickReport` (Bài tập mở rộng): Thẻ KPI báo cáo doanh thu ca (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) được bảo vệ phân quyền 2 lớp.
* **Phân quyền RBAC 3 vai trò:**

| Vai trò | Quyền truy cập phân hệ |
| :--- | :--- |
| **Admin** | Toàn quyền (`POS`, `Danh mục`, `Sản phẩm`, `Khách hàng`, `Báo cáo`, `Quản trị User`) |
| **Cashier** | `POS`, `Khách hàng` |
| **Warehouse** | `Danh mục`, `Sản phẩm` |

* **Dữ liệu mẫu Pure Food:** Seed dữ liệu thực phẩm hữu cơ (Rau củ quả, Trái cây, Ngũ cốc, Thịt cá & Trứng sạch, Sữa hạt) kèm mã vạch `PF001`–`PF005` để kiểm thử trên `FormPOS`.
