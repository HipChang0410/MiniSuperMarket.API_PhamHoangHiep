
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
