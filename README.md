# De1_TranVanAnh_980 - Quản Lý Cửa Hàng Trái Cây (ASP.NET MVC)

## 1. Yêu cầu môi trường
- **Hệ điều hành:** Windows
- **IDE:** Visual Studio 2022 (phiên bản 17.13 trở lên để mở `.slnx`) hoặc Visual Studio 2026, cài đặt workload **ASP.NET and web development** và **.NET Framework 4.7.2 targeting pack**
- **CSDL:** SQL Server (Default instance `.`, SQL Express `.\SQLEXPRESS`, hoặc LocalDB `(localdb)\MSSQLLocalDB`)

## 2. Clone mã nguồn
```bash
git clone https://github.com/ngochuan255/asp.git
cd asp
```

## 3. Khởi tạo cơ sở dữ liệu
Chạy file `Database/CuaHangTraiCay.sql` để tạo database `CuaHangTraiCay`, các bảng (`HangSanXuat`, `SanPham`) và dữ liệu mẫu:

- **Cách 1 (SSMS):** Mở `Database/CuaHangTraiCay.sql` bằng SQL Server Management Studio rồi nhấn **Execute** (F5).
- **Cách 2 (Dòng lệnh `sqlcmd`):**
  ```powershell
  sqlcmd -S . -E -C -i Database\CuaHangTraiCay.sql
  ```

## 4. Cấu hình chuỗi kết nối
Kiểm tra thẻ `<connectionStrings>` trong `De1_TranVanAnh_980/Web.config`:
```xml
<add name="TraiCayContext" connectionString="data source=.;initial catalog=CuaHangTraiCay;integrated security=True;trustservercertificate=True;MultipleActiveResultSets=True;App=EntityFramework" providerName="System.Data.SqlClient" />
```
Mặc định đang dùng `data source=.` cho SQL Server default instance trên máy cục bộ. Nếu máy khác dùng instance khác, đổi `data source=.` thành `.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB` (hoặc tên máy/instance tương ứng).

## 5. Mở project, khôi phục NuGet và chạy
1. Mở file `De1_TranVanAnh_980.slnx` bằng Visual Studio (nếu dùng bản Visual Studio cũ hơn chưa hỗ trợ `.slnx`, mở trực tiếp `De1_TranVanAnh_980/De1_TranVanAnh_980.csproj`).
2. Visual Studio sẽ tự động khôi phục các gói NuGet trong `packages.config` khi build (hoặc chuột phải vào Solution → **Restore NuGet Packages**).
3. Nhấn **F5** hoặc **Ctrl+F5** để build và chạy ứng dụng trên IIS Express.
