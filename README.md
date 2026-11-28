# QTKD — Hệ thống Quản trị Kinh doanh (Phase 2)

Web API quản lý **Khách hàng – Hợp đồng – Bảng giá** cho bài thực hành Phase 2 (tuần 05–07).

Công nghệ: C# · ASP.NET Core Web API (.NET 10) · Entity Framework Core 10 · PostgreSQL (Npgsql) · xUnit (tuần 07).

> Tuần 05: tạo nền tảng — solution, CSDL PostgreSQL qua migration, dữ liệu mẫu và API đọc dữ liệu.

## Cấu trúc

```
QTKD.slnx
src/
  QTKD.Api/             # Tầng API: Controllers, Program.cs, cấu hình, Swagger
  QTKD.Application/     # Tầng nghiệp vụ: DTO, interface service (tuần 06 thêm quy tắc CTR-01..03)
  QTKD.Domain/          # Entity + enum: Customer, Contract, PriceList, PriceItem
  QTKD.Infrastructure/  # Truy cập dữ liệu: QtkdDbContext, cấu hình EF, seed, migrations, query services
tests/                  # (tuần 07) xUnit unit + integration test
docs/                   # Sơ đồ thành phần, tài liệu API, minh chứng
```

Chi tiết thành phần: [docs/architecture.md](docs/architecture.md). Tài liệu API: [docs/api.md](docs/api.md).

## 1. Yêu cầu cài đặt

| Công cụ | Phiên bản dùng |
|---|---|
| .NET SDK | 10.0.x (`dotnet --list-sdks`) |
| PostgreSQL | 14+ (đã thử với 18) |
| dotnet-ef | 10.x — `dotnet tool install --global dotnet-ef` |

## 2. Cấu hình database

Chuỗi kết nối tên `QtkdDb`. **Không ghi mật khẩu vào `appsettings.json`** (để trống trong repo). Chọn một trong hai cách:

**Cách A — user-secrets (khuyên dùng khi phát triển):**

```bash
dotnet user-secrets set "ConnectionStrings:QtkdDb" "Host=localhost;Port=5432;Database=qtkd_dev;Username=postgres;Password=<mat_khau>" --project src/QTKD.Api
```

**Cách B — biến môi trường:**

```powershell
# PowerShell
$env:ConnectionStrings__QtkdDb = "Host=localhost;Port=5432;Database=qtkd_dev;Username=postgres;Password=<mat_khau>"
```

```bash
# bash
export ConnectionStrings__QtkdDb="Host=localhost;Port=5432;Database=qtkd_dev;Username=postgres;Password=<mat_khau>"
```

Database `qtkd_dev` không cần tạo trước — lệnh migration sẽ tự tạo.

## 3. Chạy migration

```bash
dotnet ef database update --project src/QTKD.Infrastructure --startup-project src/QTKD.Api
```

Migration `InitialCreate` tạo 4 bảng `customers`, `contracts`, `price_lists`, `price_items` (+ bảng `__EFMigrationsHistory`) với khóa chính, khóa ngoại, unique index, check constraint và chèn dữ liệu mẫu:

| Bảng | Dữ liệu mẫu |
|---|---|
| customers | KH-0001 Công ty TNHH Minh Phát (Active), KH-0002 Công ty CP Thương mại An Bình (Inactive) |
| contracts | HD-2026-018 — khách hàng Minh Phát, **Draft**, StartDate 2026-12-01, còn thiếu EndDate/TotalValue |
| price_lists | Bảng giá cơ bản 2026 (hiệu lực 2026-01-01 → 2026-12-31) |
| price_items | DV-HOST 1.500.000/tháng; DV-SUPPORT 350.000/giờ |

Kiểm tra trong PostgreSQL:

```sql
\c qtkd_dev
\dt
SELECT id, code, name, status FROM customers;
SELECT id, contract_no, customer_id, start_date, end_date, status FROM contracts;
SELECT pl.name, pi.service_code, pi.unit_price
FROM price_lists pl JOIN price_items pi ON pi.price_list_id = pl.id;
```

Tạo migration mới khi đổi model (tuần 06):

```bash
dotnet ef migrations add <TenMigration> --project src/QTKD.Infrastructure --startup-project src/QTKD.Api --output-dir Persistence/Migrations
```

## 4. Khởi động API

```bash
dotnet run --project src/QTKD.Api --launch-profile http
```

- API: `http://localhost:5223`
- Swagger UI: `http://localhost:5223/swagger`
- OpenAPI JSON: `http://localhost:5223/openapi/v1.json`

## 5. Thử endpoint

| Method | URL | Kết quả |
|---|---|---|
| GET | `/api/customers` | 200 — danh sách khách hàng |
| GET | `/api/customers/{id}` | 200 / 404 |
| GET | `/api/contracts/{id}` | 200 — hợp đồng kèm khách hàng, bảng giá / 404 |
| GET | `/api/pricelists` | 200 — bảng giá kèm PriceItem |
| GET | `/api/pricelists/{id}` | 200 / 404 |

```bash
curl http://localhost:5223/api/customers
curl http://localhost:5223/api/contracts/1
```

Hoặc mở `src/QTKD.Api/QTKD.Api.http` trong VS Code (REST Client) / Visual Studio / Rider, hoặc Swagger UI.

Đối chiếu: số bản ghi và giá trị trả về phải khớp với các câu `SELECT` ở mục 3.

## 6. Ghi chú thiết kế / giả định

- Trạng thái lưu dạng chuỗi (`Draft`, `PendingApproval`, …) để dễ đọc khi xem trực tiếp trong DB.
- Tên bảng/cột dùng snake_case (EFCore.NamingConventions) theo thói quen PostgreSQL.
- Dữ liệu mẫu được chèn qua `HasData` nên nằm trong migration; Npgsql tự đặt lại sequence identity sau khi seed nên bản ghi tạo mới không trùng Id.
- `Contract.EndDate`, `TotalValue`, `PriceListId` cho phép null khi còn Draft — việc bắt buộc các trường này khi gửi trình duyệt là quy tắc CTR-02, sẽ kiểm tra ở tầng nghiệp vụ tuần 06.
- Các trường thêm ngoài gợi ý (Code, TaxCode, Title, TotalValue, ExpiryDate, ServiceName, Unit…) là giả định của nhóm, cần đối chiếu với đặc tả Phase 1.
