# EduHub Ch02 — Refactoring với SOLID và Design Patterns

Dự án refactor `ClubManager` (vi phạm SOLID) sang kiến trúc tách lớp rõ ràng, phụ thuộc qua interface và áp dụng 4 Design Pattern: **Factory**, **Decorator**, **Strategy**, **Observer**.

## Cấu trúc thư mục

```text
starter/
├── Ch02.Refactor/
│   ├── Domain/          # Club, Member, Event (quy tắc nghiệp vụ cốt lõi)
│   ├── Logging/         # IAppLogger, FileAppLogger
│   ├── Notifications/   # NotificationChannel, INotificationService, Factory & 3 kênh
│   ├── Patterns/
│   │   ├── Observers/   # IEventObserver, EmailNotifier, LogNotifier
│   │   └── Strategies/  # IReportStrategy, ConsoleReportStrategy, CsvReportStrategy
│   ├── Repositories/    # IClubRepository, InMemoryClubRepository, LoggingClubRepository
│   ├── Services/        # ClubService, EventService, ReportService
│   ├── ClubManager.cs   # Code gốc để đối chiếu phân tích SOLID
│   └── Program.cs       # Composition root (nơi duy nhất dùng `new` class cụ thể)
├── Ch02.Refactor.Tests/
│   └── DomainTests.cs   # Unit test AAA cho Club và Event (xUnit)
└── docs/
    └── solid-analysis.md
```

## Tóm tắt phân tích SOLID

Xem chi tiết tại [docs/solid-analysis.md](docs/solid-analysis.md). Các vi phạm chính trong `ClubManager.cs`:

- **SRP**: Một class vừa lưu dữ liệu, validate, ghi file log, gửi thông báo, vừa in báo cáo.
- **OCP**: Chuỗi `if/else` chọn kênh thông báo trong `CreateClub` và cách xuất báo cáo cố định trong `PrintClubReport`.
- **DIP**: Gọi trực tiếp `File.AppendAllText` và `Console.WriteLine` ngay trong nghiệp vụ.
- **ISP / Đóng gói**: `GetAllClubs()` trả thẳng `List<Club>` nội bộ thay vì interface truy xuất trừu tượng chỉ đọc.

## Lý do chọn 4 Design Patterns cho EduHub

| Pattern (Nhóm) | Áp dụng | Lý do chọn cho EduHub |
| --- | --- | --- |
| **Factory** (Creational) | `INotificationServiceFactory`, `NotificationServiceFactory` tạo `Email`/`Sms`/`Slack` | Loại bỏ chuỗi `if/else` khi chọn kênh gửi thông báo; `ClubService` không cần biết class cụ thể nào được khởi tạo. Thêm kênh mới chỉ cần đăng ký thêm vào dictionary ở `Program.cs`. |
| **Decorator** (Structural) | `LoggingClubRepository` bọc `IClubRepository` | Ghi log mọi thao tác truy cập kho dữ liệu mà không phải sửa `InMemoryClubRepository`. Có thể bật/tắt logging chỉ bằng cách bọc hoặc không bọc decorator tại `Program.cs`. |
| **Strategy** (Behavioral) | `IReportStrategy` với `ConsoleReportStrategy`, `CsvReportStrategy` | Cho phép đổi định dạng xuất báo cáo ngay tại runtime trong `ReportService.Generate(...)`. Thêm định dạng mới (JSON, Markdown...) không làm thay đổi code `ReportService`. |
| **Observer** (Behavioral) | `IEventObserver` với `EmailNotifier`, `LogNotifier` | Tách biệt hành động tạo sự kiện (`EventService`) với các phản ứng phụ (gửi email, ghi log). Có thể thêm/bớt người nghe mới mà không sửa `EventService`. |

## Sơ đồ lớp (Mermaid)

```mermaid
classDiagram
    class IClubRepository {
        <<interface>>
        +Add(Club club)
        +GetById(Guid id) Club?
        +GetAll() IReadOnlyList~Club~
        +AddMember(Member member)
        +GetMembers(Guid clubId) IReadOnlyList~Member~
    }
    class InMemoryClubRepository
    class LoggingClubRepository {
        -IClubRepository _inner
        -IAppLogger _logger
    }
    IClubRepository <|.. InMemoryClubRepository
    IClubRepository <|.. LoggingClubRepository
    LoggingClubRepository o-- IClubRepository

    class INotificationService {
        <<interface>>
        +Send(string recipient, string message)
    }
    class EmailNotificationService
    class SmsNotificationService
    class SlackNotificationService
    INotificationService <|.. EmailNotificationService
    INotificationService <|.. SmsNotificationService
    INotificationService <|.. SlackNotificationService

    class INotificationServiceFactory {
        <<interface>>
        +Create(NotificationChannel channel) INotificationService
    }
    class NotificationServiceFactory
    INotificationServiceFactory <|.. NotificationServiceFactory
    NotificationServiceFactory ..> INotificationService : creates

    class IEventObserver {
        <<interface>>
        +OnEventCreated(Event ev, Club club, IReadOnlyList~Member~ members)
    }
    class EmailNotifier
    class LogNotifier
    IEventObserver <|.. EmailNotifier
    IEventObserver <|.. LogNotifier

    class IReportStrategy {
        <<interface>>
        +Format(IReadOnlyList~ClubReportRow~ rows) string
    }
    class ConsoleReportStrategy
    class CsvReportStrategy
    IReportStrategy <|.. ConsoleReportStrategy
    IReportStrategy <|.. CsvReportStrategy

    class ClubService
    class EventService
    class ReportService
    ClubService --> IClubRepository
    ClubService --> INotificationServiceFactory
    EventService --> IClubRepository
    EventService o-- IEventObserver
    ReportService --> IClubRepository
    ReportService ..> IReportStrategy
```

## Cách build, test và chạy

```bash
dotnet build Ch02.Refactor.sln
dotnet test Ch02.Refactor.sln
dotnet run --project Ch02.Refactor
```
