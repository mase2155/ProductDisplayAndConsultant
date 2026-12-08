# Hướng dẫn triển khai (Deploy) Website Nội thất Hoàng Hoan

Dự án đã được cấu hình sẵn để triển khai lên **Hosting ASP.NET Core (MonsterASP.NET / Azure / IIS)** hoặc **VPS Linux + Docker**.

---

## 1. Chuẩn bị cơ sở dữ liệu (SQL Server)

Bạn có 2 cách đưa CSDL lên server:

### Cách A — Xuất toàn bộ bảng + dữ liệu từ máy cá nhân (Khuyên dùng)
1. Mở **SQL Server Management Studio (SSMS)**, chuột phải vào database `HoangHoanFurniture`.
2. Chọn **Tasks → Generate Scripts…**
3. Chọn **Script entire database and all database objects**.
4. Ở bước **Set Scripting Options**, nhấn **Advanced** → tìm mục **Types of data to script** → đổi thành **Schema and data**.
5. Lưu ra file `.sql` (mã hóa UTF-8) rồi chạy file này trên SQL Server online.

### Cách B — Tạo mới schema trống
Chạy file `Group1_VHVL_K64/DatabaseScripts/InitFullSchema.sql` trên database trống, sau đó tự thêm dữ liệu danh mục, sản phẩm và tài khoản `Admin`.

---

## 2. Phương án 1: Hosting ASP.NET + SQL Server (MonsterASP.NET / Azure / IIS)

1. Tạo Web App (.NET 8) và SQL Server database trên nhà cung cấp hosting.
2. Nạp dữ liệu vào SQL Server online bằng file `.sql` ở Mục 1.
3. Publish project từ máy cá nhân:
   ```powershell
   dotnet publish Group1_VHVL_K64\Group1_VHVL_K64.csproj -c Release -o ./publish
   ```
4. Upload toàn bộ nội dung thư mục `./publish` lên hosting (hoặc publish trực tiếp từ Visual Studio).
5. Cấu hình biến môi trường (hoặc sửa `appsettings.json` trên server — **không commit lên Git**):
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `ConnectionStrings__DefaultConnection` = `Server=<host>;Database=<db>;User Id=<user>;Password=<pass>;MultipleActiveResultSets=True;TrustServerCertificate=True;`
6. Kiểm tra sức khỏe ứng dụng tại `https://<domain-cua-ban>/health` (trả về `{"status":"Healthy"}`).

---

## 3. Phương án 2: VPS Linux (Ubuntu >= 2GB RAM) + Docker Compose

1. Cài Docker và Docker Compose trên VPS.
2. Clone repository lên VPS và tạo file `.env` từ mẫu:
   ```bash
   cp .env.example .env
   nano .env   # Đổi SA_PASSWORD thành mật khẩu mạnh
   ```
3. Khởi chạy container:
   ```bash
   docker compose up -d --build
   ```
4. Tạo database `HoangHoanFurniture` và nạp file `.sql` vào container `hoanghoan-sqlserver`:
   ```bash
   docker exec -it hoanghoan-sqlserver /opt/mssql-tools18/bin/sqlcmd \
     -S localhost -U sa -P "<SA_PASSWORD>" -C \
     -Q "CREATE DATABASE HoangHoanFurniture;"
   ```
   Sau đó copy file `.sql` vào container và chạy `sqlcmd -i ...`.
5. Đặt **Nginx** hoặc **Caddy** làm Reverse Proxy trỏ tên miền (cổng 80/443, SSL miễn phí Let's Encrypt) về `http://127.0.0.1:8080`.
   - Ứng dụng đã bật `UseForwardedHeaders()` nên tự nhận đúng HTTPS và IP khách hàng phía sau Nginx/Caddy/Cloudflare.

---

## 4. Biến môi trường hỗ trợ

| Biến môi trường | Ý nghĩa |
|---|---|
| `ConnectionStrings__DefaultConnection` | Chuỗi kết nối SQL Server production (bắt buộc) |
| `ASPNETCORE_ENVIRONMENT` | Đặt `Production` khi chạy thật |
| `ASPNETCORE_DISABLE_HTTPS_REDIRECTION` | Đặt `true` nếu SSL được xử lý ở Reverse Proxy (Nginx/Caddy/Cloudflare) |
| `DATA_PROTECTION_KEYS_PATH` | Đường dẫn thư mục lưu key mã hóa cookie để không mất đăng nhập khi restart |
