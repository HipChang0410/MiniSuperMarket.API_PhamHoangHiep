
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
