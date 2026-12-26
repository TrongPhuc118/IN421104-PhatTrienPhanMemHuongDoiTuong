# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database (starter)

Bài tập Ch04, đánh giá theo HĐ1.3 (Bài tập chương). Đọc đề bài đầy đủ ở `../de-bai.html` và rubric ở `../rubric.html`.
CLO liên quan: CLO1, CLO2, CLO4 (và CLO5, CLO7 qua quy trình Pull Request và tự nghiên cứu).

Starter đã build được. Mọi chỗ cần bạn viết đều có `// TODO [Nhiệm vụ n]` khớp với đề bài.

## Chạy

```bash
docker compose up -d                       # PostgreSQL 16 (DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
dotnet build
dotnet test                                # chạy toàn bộ unit test (Domain + Moq handler tests)
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API
dotnet ef database update --project EduHub.Infrastructure --startup-project EduHub.API
dotnet run --project EduHub.API --urls http://localhost:5000     # Swagger: http://localhost:5000/swagger
```

Cài công cụ nếu chưa có: `dotnet tool install --global dotnet-ef`.

Khi chạy ở môi trường `Development`, `Database:AutoMigrate` mặc định bật nên ứng dụng sẽ tự động chạy migration và seed dữ liệu mẫu (3 câu lạc bộ, 2 sự kiện, 3 thành viên — không bị nhân đôi khi chạy lại).

## Danh sách TODO theo nhiệm vụ

| Nhiệm vụ | Việc cần làm | Nơi làm |
|---|---|---|
| 1. EF Core, PostgreSQL, migration, seeding (20đ) | `OnModelCreating`, `SeedAsync`, `AddDbContext`, tự động migrate khi khởi động, migration `Init` | `EduHubDbContext.cs`, `Program.cs` |
| 2. Repository và Unit of Work (15đ) | `EfUnitOfWork`, các hàm truy vấn của repository, DI | `Repositories/*.cs` |
| 3. CRUD, DTO, validation, phân trang (25đ) | `SearchAsync` (filter, order, skip/take), `EventService`, `ClubService`, `GetEventsQueryHandler`, validation trong `Requests.cs` | `EduHub.Application`, `Requests.cs` |
| 4. Registration API (15đ) | đăng ký, hủy, danh sách đăng ký, các test Moq | `RegisterForEventCommand.cs`, `RegistrationQueries.cs`, `EfRegistrationRepository.cs`, `EduHub.Tests` |
| 5. Dapper cho báo cáo (10đ) | câu SQL và `QueryAsync` | `DapperEventReportQuery.cs` |
| 6. ProblemDetails và Serilog (15đ) | `GlobalExceptionHandler`, `AddProblemDetails`, cấu hình Serilog, log có cấu trúc | `GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json` |

## Ghi chú thiết kế

1. **Vì sao dự án này có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?**
   - Trong phạm vi bài toán hiện tại, hệ thống không có nghiệp vụ CRUD riêng cho `Member` (chỉ kiểm tra thành viên tồn tại khi đăng ký sự kiện thông qua `IRegistrationRepository.MemberExistsAsync`), nên tạo thêm `IMemberRepository` sẽ dư thừa (vi phạm nguyên tắc YAGNI).
   - Không dùng generic `IRepository<T>` vì mỗi entity/aggregate có nhu cầu truy vấn khác nhau (ví dụ `IEventRepository` cần lọc theo `clubId` và `search`, `IRegistrationRepository` cần `CountActiveByEventIdAsync`, `GetByEventAsync` ghép với `Member`). Generic repository vừa tạo lớp trừu tượng thừa trên `DbSet<T>`, vừa dễ rò rỉ `IQueryable` hoặc thiếu các hàm đặc thù nghiệp vụ.

2. **`IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work? Nêu một lý do giữ và một lý do bỏ.**
   - **Lý do giữ:** Giúp lớp `EduHub.Application` và `EduHub.Domain` không phụ thuộc trực tiếp vào Entity Framework Core (`DbContext`), tuân thủ Dependency Inversion (Clean Architecture), đồng thời dễ mock `IUnitOfWork` bằng Moq trong unit test để kiểm chứng `SaveChangesAsync` chỉ được gọi đúng một lần khi hợp lệ và không được gọi khi lỗi nghiệp vụ.
   - **Lý do bỏ:** `DbContext` vốn đã triển khai sẵn Unit of Work và Identity Map; bọc thêm `IUnitOfWork` chỉ tạo thêm một lớp trung gian (abstraction) và boilerplate. Trong các dự án nhỏ hoặc dùng thẳng EF Core với test tích hợp (Testcontainers/SQLite), việc bỏ `IUnitOfWork` giúp code gọn hơn và tận dụng trực tiếp mọi tính năng của EF Core.

## Quy trình nộp bài

Làm trên nhánh `feature/ch04-<mssv>`, mỗi tính năng một commit theo Conventional Commits (ví dụ `feat(db): add EF Core mappings and Init migration`), rồi mở Pull Request về `main`, mô tả đủ what, why, how to test.
