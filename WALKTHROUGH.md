# Walkthrough — Tổng hợp tiến độ dự án SLib23t1080073

Tài liệu này ghi lại toàn bộ những hạng mục đã thực hiện trong dự án **SLib23t1080073** (Hệ thống Quản lý Thư viện) tính đến thời điểm hiện tại, kèm bảng tiến độ từng module và nhật ký thay đổi.

---

## 1. Tổng quan công nghệ & thiết lập ban đầu

- **Nền tảng**: ASP.NET Core MVC (`.NET 9.0`)
- **Kiến trúc**: N-Layer kết hợp Repository Pattern và Dependency Injection (DI)
- **Truy cập dữ liệu**: Dapper + `Microsoft.Data.SqlClient` kết nối SQL Server (`LibraryManagementDB` qua `DefaultConnection` trong `appsettings.json`)
- **Giao diện (UI)**: Razor Views + Bootstrap 5 + AdminLTE
- **Tài liệu đã có**:
  - Đặc tả cơ sở dữ liệu: `DB/Đặc tả CSDL LibraryManagementSystem.docx`
  - Tài liệu kiến trúc & quy ước code: `ARCHITECTURE.md`

---

## 2. Cấu trúc Solution

Solution gồm 5 project chính theo chiều phụ thuộc `WebApp → BusinessLayer → DataLayer.Interfaces → Models` (riêng `DataLayer.SQLServer` được tham chiếu ở `WebApp` để đăng ký DI):

| Project | Trạng thái | Vai trò |
|---|---|---|
| `SLib23t1080073.Models` | Đã hoàn thiện cơ bản | Chứa 14 Entities, DTO (`AuthDtos`) và các hằng số DB (`DatabaseConstant`). |
| `SLib23t1080073.DataLayer.Interfaces` | Đang triển khai (8/11 module) | Chứa `ICommonRepository<T>` và 8 interface kế thừa `ICommonRepository<T>`. |
| `SLib23t1080073.DataLayer.SQLServer` | Đang triển khai (8/11 module) | Chứa `DbHelper` và 8 lớp Repository dùng Dapper. |
| `SLib23t1080073.BusinessLayer` | Đang triển khai (4 Service) | Chứa các lớp Service xử lý nghiệp vụ, xác thực và validate. |
| `SLib23t1080073.WebApp` | Đang triển khai | Startup project chứa DI (`Program.cs`), Layout, Controllers và Views. |

---

## 3. Chi tiết những gì đã làm theo từng tầng

### 3.1. Tầng Models (`SLib23t1080073.Models`)
- **Entities (`Entities/`)**: Đã tạo đủ **14 thực thể** bám sát thiết kế CSDL, có XML comment tiếng Việt và khai báo nullable rõ ràng:
  - Nhóm danh mục: `Author`, `Category`, `Language`, `Location`, `MemberType`, `Publisher`.
  - Nhóm sách: `Book`, `BookAuthor`, `BookCategory`, `BookCopy`.
  - Nhóm người dùng & nghiệp vụ mượn/trả: `Member`, `Employee`, `Loan`, `LoanItem`.
- **DTOs (`DTOs/`)**: Đã thêm `AuthDtos.cs` (`LoginRequestDto`) phục vụ chức năng đăng nhập.
- **Constants (`Constants/DatabaseConstant.cs`)**: Đã định nghĩa 26 hằng số theo quy ước `TENBANG_TENCOT_GIATRI` cho `BookCopies`, `Members`, `Loans` và `LoanItems`.

### 3.2. Tầng DataLayer.Interfaces (`SLib23t1080073.DataLayer.Interfaces`)
- Đã định nghĩa interface nền `ICommonRepository<T>` (`CommonRepository.cs`) với 6 phương thức bất đồng bộ:
  - `ListAsync()`, `GetAsync(int id)`, `AddAsync(T data)`, `UpdateAsync(T data)`, `DeleteAsync(int id)`, `InUsedAsync(int id)`.
- Đã chuẩn hóa **8 interface** kế thừa `ICommonRepository<T>`:
  - `IAuthorRepository`, `ICategoryRepository`, `ILanguageRepository`, `ILocationRepository`, `IMemberTypeRepository`, `IPublisherRepository`, `IBookRepository`, `IEmployeeRepository` *(có thêm `GetByEmailAsync`)*.

### 3.3. Tầng DataLayer.SQLServer (`SLib23t1080073.DataLayer.SQLServer`)
- Đã xây dựng **`DbHelper.cs`** đọc chuỗi kết nối `DefaultConnection` từ `IConfiguration` và cung cấp phương thức `GetConnection()`.
- Đã cài đặt **8 Repository** bằng Dapper (`Repositories/`):
  - Nhóm danh mục (đủ 6 thao tác của `ICommonRepository<T>`, `GetAsync` theo khóa chính, `AddAsync` trả về `SCOPE_IDENTITY()`, `InUsedAsync` kiểm tra khóa ngoại): `AuthorRepository`, `CategoryRepository`, `LanguageRepository`, `LocationRepository`, `MemberTypeRepository`, `PublisherRepository`.
  - Nhóm nghiệp vụ: `BookRepository` *(đã xong `ListAsync`, đang triển khai tiếp Create/Edit/Delete)*, `EmployeeRepository` *(đủ 6 thao tác CRUD + `GetByEmailAsync`)*.

### 3.4. Tầng BusinessLayer (`SLib23t1080073.BusinessLayer`)
- Đã xây dựng **4 Service**:
  - **`AuthorService.cs`**: Đủ `ListAsync`, `GetAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`; validate tên tác giả, ngày sinh/ngày mất và kiểm tra `InUsedAsync` trước khi xóa.
  - **`PublisherService.cs`**: Đủ `ListAsync`, `GetAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`; validate tên nhà xuất bản, ID hợp lệ và kiểm tra `InUsedAsync` trước khi xóa.
  - **`BookService.cs`**: Đã xong `ListAsync()` *(đang triển khai tiếp Create/Edit/Delete)*.
  - **`AccountService.cs`**: Đã xong `LoginAsync(email, password)` kiểm tra tài khoản nhân viên, đối chiếu mật khẩu trực tiếp và trạng thái `IsWorking`.

### 3.5. Tầng Presentation (`SLib23t1080073.WebApp`)
- **Cấu hình DI & Xác thực (`Program.cs`)**:
  - Đăng ký `Singleton` cho `DbHelper`; `Scoped` cho 8 Repository và 4 Service (`AuthorService`, `PublisherService`, `BookService`, `AccountService`).
  - Cấu hình **Cookie Authentication** (`LoginPath = "/Account/Login"`, `LogoutPath = "/Account/Logout"`) cùng `FallbackPolicy` yêu cầu đăng nhập cho toàn bộ ứng dụng, thêm `app.UseAuthentication()` trước `app.UseAuthorization()`.
  - Cấu hình pipeline chuẩn MVC và route mặc định `{controller=Home}/{action=Index}/{id?}`.
- **Giao diện chung (`Views/Shared/` & `wwwroot/`)**:
  - Đã tích hợp **AdminLTE + Bootstrap 5** vào `_Layout.cshtml` (tiêu đề tab động theo `@ViewBag.Title`) cùng các Partial View `_PartialHeader.cshtml` *(hiển thị tên/email nhân viên đăng nhập và nút Thoát POST có AntiForgeryToken)*, `_PartialSidebar.cshtml`, `_PartialFooter.cshtml`, `_PartialScripts.cshtml`.
  - Menu điều hướng hoàn chỉnh trong `_PartialSidebar.cshtml` gồm 2 nhóm *Quản lý dữ liệu* (6 mục) và *Quản lý nghiệp vụ* (5 mục).
- **Controllers & Views**:
  - **`Account`**: Hoàn chỉnh Đăng nhập (`Login` GET/POST, `[AllowAnonymous]`) và Đăng xuất (`Logout` POST với `[ValidateAntiForgeryToken]`) cùng giao diện `Views/Account/Login.cshtml` theo chuẩn AdminLTE.
  - **`Author`**: Hoàn chỉnh CRUD (`Index`, `Create`, `Edit`, `Delete`) với `[ValidateAntiForgeryToken]`, `GetAsync(id)`, mặc định `IsActive = true` khi tạo mới, và thông báo qua `TempData`/`ViewBag`.
  - **`Publisher`**: Hoàn chỉnh CRUD (`Index`, `Create`, `Edit`, `Delete`) với `[ValidateAntiForgeryToken]`, `GetAsync(id)`, mặc định `IsActive = true` khi tạo mới, hiển thị `TempData` và xử lý trạng thái bảng rỗng.
  - **`Book`**: Đã hoàn thành phần hiển thị danh sách (`Index` Controller & View).
  - **Các module còn lại** (`Category`, `Language`, `Location`, `MemberType`, `Member`, `Employee`, `Loan`, `LoanItem`): Đã tạo sẵn khung Controller và View `Index.cshtml` để liên kết với Sidebar.

---

## 4. Bảng tổng hợp tiến độ các Module

| Nhóm | Module | Entity | Interface | SQL Repo | Service | DI (`Program.cs`) | Controller | Views |
|---|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Danh mục | **Author** | Xong | Xong | Xong | Xong | Xong | Đủ CRUD | Đủ CRUD |
| Danh mục | **Publisher** | Xong | Xong | Xong | Xong | Xong | Đủ CRUD | Đủ CRUD |
| Danh mục | **Category** | Xong | Xong | Xong | Chưa | Repo xong | Khung rỗng | `Index` rỗng |
| Danh mục | **Language** | Xong | Xong | Xong | Chưa | Repo xong | Khung rỗng | `Index` rỗng |
| Danh mục | **Location** | Xong | Xong | Xong | Chưa | Repo xong | Khung rỗng | `Index` rỗng |
| Danh mục | **MemberType** | Xong | Xong | Xong | Chưa | Repo xong | Khung rỗng | `Index` rỗng |
| Nghiệp vụ | **Book** *(+ BookAuthor, BookCategory, BookCopy)* | Xong | Xong | `ListAsync` | `ListAsync` | Xong | `Index` | `Index` |
| Nghiệp vụ | **Member** | Xong | Chưa | Chưa | Chưa | Chưa | Khung rỗng | `Index` rỗng |
| Nghiệp vụ | **Employee** | Xong | Xong | Xong | `AccountService` | Xong | Khung rỗng | `Index` rỗng |
| Xác thực | **Account (Login/Logout)** | `LoginRequestDto` | `IEmployeeRepository` | `EmployeeRepository` | `AccountService` | Xong | `Login`, `Logout` | `Login` |
| Nghiệp vụ | **Loan** | Xong | Chưa | Chưa | Chưa | Chưa | Khung rỗng | `Index` rỗng |
| Nghiệp vụ | **LoanItem** | Xong | Chưa | Chưa | Chưa | Chưa | Khung rỗng | `Index` rỗng |

---

## 5. Các lỗi / tồn đọng hiện tại

- **Cấu hình chuỗi kết nối (`appsettings.json`)**: Đang lưu mật khẩu SQL Server `sa` trực tiếp trong `appsettings.json` (cân nhắc chuyển sang `appsettings.Development.json` hoặc User Secrets trước khi đẩy lên môi trường công khai).

---

## 6. Đề xuất các bước tiếp theo

1. **Hoàn thiện nốt 4 module danh mục đã có Interface + Repository**: Viết Service, đăng ký DI, Controller và Views CRUD cho `Category`, `Language`, `Location`, `MemberType`.
2. **Triển khai nhóm nghiệp vụ chính**: Lần lượt hoàn thiện `Book` (cùng bảng phụ `BookAuthor`, `BookCategory`, `BookCopy`), `Member`, `Employee`, và luồng mượn/trả sách `Loan` + `LoanItem`.

---

## 7. Nhật ký thay đổi

### [2026-12-08] Triển khai tính năng Đăng nhập / Đăng xuất (`Account` + Cookie Authentication)
- **Phạm vi**: `Models` (`AuthDtos`), `DataLayer.Interfaces` (`IEmployeeRepository`), `DataLayer.SQLServer` (`EmployeeRepository`), `BusinessLayer` (`AccountService`), `WebApp` (`Program.cs`, `AccountController`, `Views/Account/Login.cshtml`, `Views/Shared/_PartialHeader.cshtml`)
- **Nội dung đã làm**:
  - Tạo `LoginRequestDto` trong `SLib23t1080073.Models/DTOs/AuthDtos.cs`.
  - Tạo `IEmployeeRepository` và `EmployeeRepository` (Dapper) kèm phương thức `GetByEmailAsync(string email)`.
  - Tạo `AccountService.LoginAsync(email, password)` kiểm tra email, so sánh trực tiếp mật khẩu với `Employees.Password` và xác nhận `IsWorking == true`.
  - Cấu hình Cookie Authentication + `FallbackPolicy` yêu cầu đăng nhập toàn ứng dụng trong `Program.cs`, đăng ký DI cho `IEmployeeRepository`/`EmployeeRepository` và `AccountService`.
  - Tạo `AccountController` (`Login` GET/POST, `Logout` POST) và giao diện `Views/Account/Login.cshtml` theo chuẩn AdminLTE.
  - Cập nhật `_PartialHeader.cshtml` hiển thị tên & email nhân viên từ Cookie Claims và gắn form đăng xuất POST có `@Html.AntiForgeryToken()`.
- **File đã thêm / sửa**:
  - Thêm: `SLib23t1080073.Models/DTOs/AuthDtos.cs`, `SLib23t1080073.DataLayer.Interfaces/IEmployeeRepository.cs`, `SLib23t1080073.DataLayer.SQLServer/Repositories/EmployeeRepository.cs`, `SLib23t1080073.BusinessLayer/AccountService.cs`, `SLib23t1080073.WebApp/Controllers/AccountController.cs`, `SLib23t1080073.WebApp/Views/Account/Login.cshtml`.
  - Sửa: `SLib23t1080073.WebApp/Program.cs`, `SLib23t1080073.WebApp/Views/Shared/_PartialHeader.cshtml`.
- **Kiểm tra**: `dotnet build SLib23t1080073.WebApp\SLib23t1080073.WebApp.csproj --no-restore -m:1 -p:UseSharedCompilation=false -c Release` thành công (**0 Warning(s), 0 Error(s)**).

### [2026-12-06] Triển khai Phần 1 module Book — Hiển thị danh sách đầu sách (`/Book/Index`)
- **Phạm vi**: `Book` (`DataLayer.Interfaces`, `DataLayer.SQLServer`, `BusinessLayer`, `Program.cs`, `BookController`, `Views/Book/Index.cshtml`)
- **Nội dung đã làm**:
  - Tạo `IBookRepository` kế thừa `ICommonRepository<Book>`.
  - Tạo `BookRepository` cài đặt `ListAsync()` truy vấn bảng `Books` sắp xếp giảm dần theo `BookId`.
  - Tạo `BookService` với phương thức `ListAsync()`.
  - Đăng ký DI cho `IBookRepository`/`BookRepository` và `BookService` trong `Program.cs`.
  - Hoàn thiện `BookController.Index()` và giao diện bảng danh sách đầu sách trong `Views/Book/Index.cshtml` (kèm thông báo `TempData`, xử lý bảng rỗng, nút `Thêm mới`/`Sửa`/`Xóa`).
- **File đã thêm / sửa**:
  - Thêm: `SLib23t1080073.DataLayer.Interfaces/IBookRepository.cs`, `SLib23t1080073.DataLayer.SQLServer/Repositories/BookRepository.cs`, `SLib23t1080073.BusinessLayer/BookService.cs`.
  - Sửa: `SLib23t1080073.WebApp/Program.cs`, `SLib23t1080073.WebApp/Controllers/BookController.cs`, `SLib23t1080073.WebApp/Views/Book/Index.cshtml`.
- **Kiểm tra**: `dotnet build SLib23t1080073.slnx --no-restore -m:1 -p:UseSharedCompilation=false -c Release` thành công (**0 Warning(s), 0 Error(s)**).

### [2026-12-06] Sửa toàn bộ lỗi hiện có, hoàn thiện CRUD Author & Publisher và dọn dẹp Solution
- **Phạm vi**: `DataLayer.Interfaces`, `DataLayer.SQLServer`, `BusinessLayer`, `WebApp` (`Author`, `Publisher`, `Shared`), `SLib23t1080073.slnx`
- **Nội dung đã làm**:
  - Bổ sung `Task<T?> GetAsync(int id)` vào `ICommonRepository<T>`, chuẩn hóa cả 6 interface danh mục kế thừa `ICommonRepository<T>` (trước đó 4 interface bị rỗng và 2 interface tự khai báo lặp).
  - Cài đặt `GetAsync(int id)` và chuẩn hóa `AddAsync` trả về `SCOPE_IDENTITY()` cho cả 6 Repository SQL.
  - Bổ sung `GetAsync(int id)` vào `AuthorService` và `PublisherService`.
  - Sửa lỗi `Views/Author/Create.cshtml` bị nhầm sang `Publisher`, tối ưu `AuthorController.Edit/Delete` dùng `GetAsync`, mặc định `IsActive = true` khi tạo mới, bỏ tiêu đề lặp.
  - Bổ sung đầy đủ `Edit`/`Delete` cho `PublisherController` và Views (`Edit.cshtml`, `Delete.cshtml`), nâng cấp `Views/Publisher/Index.cshtml` (thêm cột Thao tác, hiển thị `TempData`, xử lý bảng rỗng).
  - Chuẩn hóa `_Layout.cshtml` (title động, bỏ `TestSection`) và `_PartialHeader.cshtml` (sửa link `Home`).
  - Dọn dẹp 5 file `.cshtml.cs` thừa, `Views/LoanItem/Index1.cshtml`, `_ValidationScriptsPartial.cshtml`, `wwwroot/Layout.html`, các file `Class1.cs`, file `SLib23t1080008.slnx`, và gỡ/xóa 2 project rỗng `SLib23t1080073`, `SLib23t1080073.DataLayer.Implementation`.
- **File đã thêm / sửa / xóa**:
  - Sửa: `SLib23t1080073.DataLayer.Interfaces/CommonRepository.cs`, 6 file `I*Repository.cs`, 6 file `*Repository.cs`, `AuthorService.cs`, `PublisherService.cs`, `AuthorController.cs`, `PublisherController.cs`, `Views/Author/{Index,Create,Edit}.cshtml`, `Views/Publisher/{Index,Create}.cshtml`, `Views/Shared/{_Layout,_PartialHeader}.cshtml`, `SLib23t1080073.slnx`.
  - Thêm: `SLib23t1080073.WebApp/Views/Publisher/Edit.cshtml`, `SLib23t1080073.WebApp/Views/Publisher/Delete.cshtml`.
  - Xóa: 5 file `.cshtml.cs`, `Views/LoanItem/Index1.cshtml`, `Views/Shared/_ValidationScriptsPartial.cshtml`, `wwwroot/Layout.html`, 4 file `Class1.cs`, `SLib23t1080008.slnx`, thư mục `SLib23t1080073/`, `SLib23t1080073.DataLayer.Implementation/`.
- **Kiểm tra**: `dotnet build SLib23t1080073.slnx --no-restore -m:1 -p:UseSharedCompilation=false -c Release` thành công (**0 Warning(s), 0 Error(s)**).
