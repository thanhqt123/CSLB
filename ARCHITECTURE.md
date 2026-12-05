# Kiến trúc dự án SLib23t1080073

Tài liệu tóm tắt kiến trúc, quy ước code và tiến độ hiện tại để tra cứu nhanh khi phát triển.

---

## 1. Tech Stack & Môi trường

- **Framework**: ASP.NET Core MVC (`.NET 9.0`, tương thích Visual Studio 2022)
- **Data Access**: Dapper (`2.1.89`) + `Microsoft.Data.SqlClient` (`7.1.1`)
- **Database**: SQL Server — `LibraryManagementDB` (connection string `DefaultConnection` trong `SLib23t1080073.WebApp/appsettings.json`)
- **UI**: Razor Views + Bootstrap 5 + AdminLTE (`Views/Shared/_Layout.cshtml`, `_PartialHeader`, `_PartialSidebar`, `_PartialFooter`, `_PartialScripts`)
- **URL chạy local** (`launchSettings.json`): `https://localhost:7175` | `http://localhost:5046`

---

## 2. Cấu trúc Solution & Chiều phụ thuộc (N-Layer + Repository + DI)

```text
SLib23t1080073.WebApp (Presentation - MVC, Startup Project)
 ├──► SLib23t1080073.BusinessLayer (BLL - Services)
 │     ├──► SLib23t1080073.DataLayer.Interfaces (Repository Contracts)
 │     └──► SLib23t1080073.Models (Entities & Constants)
 ├──► SLib23t1080073.DataLayer.SQLServer (DAL - Dapper, chỉ tham chiếu ở WebApp để đăng ký DI)
 │     ├──► SLib23t1080073.DataLayer.Interfaces
 │     └──► SLib23t1080073.Models
 └──► SLib23t1080073.Models
```

### Vai trò từng project
| Project | Namespace gốc | Vai trò |
|---|---|---|
| `SLib23t1080073.Models` | `SLib23t1080073.Models` | Entities (`Entities/*.cs`), hằng số DB (`Constants/DatabaseConstant.cs` - namespace `SLib23t1080073.Models.Constant`), thư mục `DTOs/` (đang trống). |
| `SLib23t1080073.DataLayer.Interfaces` | `SLib23t1080073.DataLayer.Interfaces` | `ICommonRepository<T>` (`CommonRepository.cs`) và các `I<Entity>Repository`. |
| `SLib23t1080073.DataLayer.SQLServer` | `SLib23t1080073.DataLayer.SQLServer` | `DbHelper` (Singleton tạo `SqlConnection`) + `Repositories/<Entity>Repository.cs` dùng Dapper. |
| `SLib23t1080073.BusinessLayer` | `SLib23t1080073.BusinessLayer` | `<Entity>Service.cs`: validate nghiệp vụ, kiểm tra `InUsedAsync` trước khi xóa, gọi repository qua interface. |
| `SLib23t1080073.WebApp` | `SLib23t1080073.WebApp` | Controllers, Views, `Program.cs` (đăng ký DI), `appsettings.json`, `wwwroot/`. |
| `SLib23t1080073` | — | Project rỗng thừa (chỉ có `Class1.cs`), không sử dụng. |
| `SLib23t1080073.DataLayer.Implementation` | — | Project rỗng thừa (chỉ có `Class1.cs`), không sử dụng. |

---

## 3. Quy tắc đặt tên & Quy ước code

### 3.1. Quy tắc đặt tên (Naming Conventions)
| Thành phần | Quy tắc | Ví dụ |
|---|---|---|
| **Project / Namespace** | `SLib23t1080073.<Tầng>` *(riêng `DatabaseConstant` dùng `.Models.Constant`)* | `SLib23t1080073.BusinessLayer` |
| **Entity / Bảng SQL** | Entity **số ít** (`PascalCase`) ↔ Bảng SQL **số nhiều** (`PascalCase`) | `Author` ↔ `Authors`, `BookCopy` ↔ `BookCopies` |
| **Khóa chính / Khóa ngoại** | `<TênEntity>Id` | `AuthorId`, `BookId`, `MemberTypeId` |
| **Interface / Repo / Service / Controller** | `I<Entity>Repository` / `<Entity>Repository` / `<Entity>Service` / `<Entity>Controller` | `IAuthorRepository`, `AuthorService`, `AuthorController` |
| **Views / Partial Views** | `Views/<Entity>/<Action>.cshtml` / `Views/Shared/_Partial<Tên>.cshtml` | `Views/Author/Index.cshtml`, `_PartialSidebar.cshtml` |
| **Method async** | `PascalCase` + hậu tố `Async` | `ListAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`, `InUsedAsync` |
| **Private field (DI)** | `_camelCase` | `_dbHelper`, `_authorRepository`, `_authorService` |
| **Hằng số DB (`DatabaseConstant`)** | **IN HOA**, mẫu `TENBANG_TENCOT_GIATRI` | `BOOKCOPIES_COPYSTATUS_AVAILABLE`, `LOANS_LOANSTATUS_ACTIVE` |

### 3.2. Kiểu dữ liệu & Comment
- `<Nullable>enable</Nullable>`: chuỗi bắt buộc dùng `string` + `= string.Empty;` (hoặc giá trị mặc định `= "Active";`); cột cho phép `NULL` dùng `string?`, `DateTime?`, `int?`, `short?`.
- Entities & Constants có XML comment `/// <summary>...</summary>` bằng tiếng Việt.

### 3.3. Interface (`DataLayer.Interfaces`)
- Interface chung `ICommonRepository<T>` (`CommonRepository.cs`):
  - `Task<IList<T>> ListAsync();`
  - `Task<int> AddAsync(T data);`
  - `Task<bool> UpdateAsync(T data);`
  - `Task<bool> DeleteAsync(int id);`
  - `Task<bool> InUsedAsync(int id);`
- Các interface cụ thể kế thừa `ICommonRepository<Entity>`. *(Gợi ý: có thể bổ sung `Task<T?> GetAsync(int id)` để tránh load toàn bảng khi Edit/Delete).*

### 3.4. Repository (`DataLayer.SQLServer/Repositories`)
- Inject `DbHelper` qua constructor.
- Mỗi hàm dùng `using var connection = _dbHelper.GetConnection();` và chạy SQL thuần qua Dapper (`QueryAsync<T>`, `ExecuteAsync`, `ExecuteScalarAsync<bool>`) với tham số `@TenCot`.
- `InUsedAsync(int id)` kiểm tra `SELECT CAST(CASE WHEN EXISTS (SELECT 1 FROM <BảngCon> WHERE <FK> = @Id) THEN 1 ELSE 0 END AS bit)`.

### 3.5. Service (`BusinessLayer`)
- Inject `I<Entity>Repository` qua constructor.
- Validate dữ liệu đầu vào (null, rỗng, id `<= 0`, ràng buộc logic ngày tháng...), ném `Exception` với thông báo tiếng Việt nếu lỗi.
- `DeleteAsync(int id)` luôn kiểm tra `await _repo.InUsedAsync(id)` trước khi gọi `DeleteAsync`.

### 3.6. Controller & Views (`WebApp`)
- Inject `<Entity>Service` qua constructor (không gọi trực tiếp Repository/`DbHelper`).
- Các action `[HttpPost]` bắt buộc dùng `[ValidateAntiForgeryToken]`, form tương ứng có `@Html.AntiForgeryToken()`.
- Thông báo UI (tiếng Việt):
  - Thành công / lỗi sau Redirect: `TempData["Success"]`, `TempData["Error"]`.
  - Lỗi validation trả lại form hiện tại: `ViewBag.Error`.
- Routing mặc định: `{controller=Home}/{action=Index}/{id?}`.
- Sidebar điều hướng định nghĩa trong `Views/Shared/_PartialSidebar.cshtml`.

### 3.7. Đăng ký DI (`SLib23t1080073.WebApp/Program.cs`)
```csharp
builder.Services.AddSingleton<DbHelper>();
builder.Services.AddScoped<I<Entity>Repository, <Entity>Repository>();
builder.Services.AddScoped<<Entity>Service>();
```

---

## 4. Tiến độ các Module

| Module | Entity | Interface | SQL Repo | Service | Controller | Views |
|---|:---:|:---:|:---:|:---:|:---:|:---:|
| **Author** | Có | Có | Có | Có | Đủ CRUD | Index, Edit, Delete *(Create bị lỗi)* |
| **Publisher** | Có | Có | Có | Có | Index, Create | Index, Create *(thiếu Edit/Delete)* |
| **Category** | Có | Có | Có | Chưa | Rỗng | Chỉ Index rỗng |
| **Language** | Có | Có | Có | Chưa | Rỗng | Chỉ Index rỗng |
| **Location** | Có | Có | Có | Chưa | Rỗng | Chỉ Index rỗng |
| **MemberType** | Có | Có | Có | Chưa | Rỗng | Chỉ Index rỗng |
| **Book** (+ BookAuthor, BookCategory, BookCopy) | Có | Chưa | Chưa | Chưa | Rỗng | Chỉ Index rỗng |
| **Member** | Có | Chưa | Chưa | Chưa | Rỗng | Chỉ Index rỗng |
| **Employee** | Có | Chưa | Chưa | Chưa | Rỗng | Chỉ Index rỗng |
| **Loan** | Có | Chưa | Chưa | Chưa | Rỗng | Chỉ Index rỗng |
| **LoanItem** | Có | Chưa | Chưa | Chưa | Rỗng | Chỉ Index (+ `Index1.cshtml` thừa) |

---

## 5. Quy trình thêm / hoàn thiện 1 Module mới (5 bước)

1. Kiểm tra Entity trong `SLib23t1080073.Models/Entities/`.
2. Tạo/kiểm tra `I<Entity>Repository` trong `SLib23t1080073.DataLayer.Interfaces/`.
3. Implement `<Entity>Repository` bằng Dapper trong `SLib23t1080073.DataLayer.SQLServer/Repositories/`.
4. Viết `<Entity>Service` trong `SLib23t1080073.BusinessLayer/`.
5. Đăng ký DI trong `SLib23t1080073.WebApp/Program.cs` → viết `<Entity>Controller` và các Views (`Index`, `Create`, `Edit`, `Delete`).

---

## 6. Các lỗi / tồn đọng đã biết

- `Views/Author/Create.cshtml` đang bị nhầm thành form & `@model` của `Publisher`.
- `PublisherController` và `Views/Publisher/` thiếu `Edit` / `Delete` (dù `PublisherService` đã có sẵn `UpdateAsync`, `DeleteAsync`).
- `AuthorController.Edit/Delete` đang gọi `ListAsync()` rồi lọc `FirstOrDefault` thay vì `GetAsync(id)`.
- Dư 5 file Razor Pages `.cshtml.cs` trong `Views/Author/` và `Views/Publisher/Create.cshtml.cs`, dư `Views/LoanItem/Index1.cshtml`, và nhiều file `Class1.cs` mặc định.

