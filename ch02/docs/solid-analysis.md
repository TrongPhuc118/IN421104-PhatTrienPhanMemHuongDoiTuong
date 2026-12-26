# Phân tích vi phạm SOLID trong `ClubManager.cs`

File nguồn phân tích: `Ch02.Refactor/ClubManager.cs`.

## Danh sách vi phạm

1. **Dòng 28–116 (`class ClubManager`)** vi phạm **SRP (Single Responsibility Principle)** vì một class duy nhất đảm nhận quá nhiều trách nhiệm: lưu trữ dữ liệu (`_clubs`, `_members`), kiểm tra quy tắc nghiệp vụ, ghi log ra file, gửi thông báo và xuất báo cáo. Hậu quả: Mọi thay đổi ở bất kỳ tính năng nào (lưu trữ, log, thông báo, báo cáo) đều phải sửa cùng một class, dễ gây lỗi dây chuyền và rất khó bảo trì hoặc tái sử dụng.

2. **Dòng 35–63 (`CreateClub`)** vi phạm **SRP** vì một method thực hiện cùng lúc 4 việc: validate tên CLB, khởi tạo và lưu `Club`, ghi file log, và gửi thông báo theo domain email. Hậu quả: Khó kiểm thử đơn vị (muốn test validate cũng có thể chạm đến I/O file và console), code khó đọc và dễ phát sinh lỗi khi chỉnh sửa.

3. **Dòng 47, 77, 94, 110 (`File.AppendAllText`)** vi phạm **DIP (Dependency Inversion Principle)** vì logic nghiệp vụ phụ thuộc trực tiếp vào lớp cụ thể `System.IO.File` và đường dẫn cố định `_logFilePath` thay vì phụ thuộc vào abstraction (`IAppLogger`). Hậu quả: Không thể đổi nơi ghi log (console, database, dịch vụ cloud) mà không sửa code nghiệp vụ; khi chạy unit test sẽ tạo tác dụng phụ ghi file thật lên đĩa.

4. **Dòng 51–62 (`CreateClub` — chuỗi `if / else if / else` theo email)** vi phạm **OCP (Open/Closed Principle)** vì cách chọn và gửi thông báo bị đóng cứng trong thân method. Hậu quả: Mỗi khi cần thêm kênh thông báo mới (SMS, Slack, Push), bắt buộc phải mở lại và sửa trực tiếp `CreateClub`, tăng nguy cơ làm hỏng logic cũ.

5. **Dòng 66–82 (`AddMemberToClub`)** vi phạm **OCP** và **DIP** vì gọi cứng `Console.WriteLine` để gửi đồng thời email và Slack ngay trong nghiệp vụ thêm thành viên. Hậu quả: Không thể bật/tắt hoặc thay thế kênh thông báo tại thời điểm chạy, và không thể mock thông báo khi viết unit test.

6. **Dòng 86–98 (`CreateEvent`)** vi phạm **SRP** và **OCP** vì ngoài việc tạo sự kiện, method này còn lặp qua danh sách thành viên để tự gửi email thông báo. Hậu quả: Khi cần thêm hành động phản ứng lúc sự kiện mới được tạo (ví dụ: ghi log riêng, gửi Slack, đẩy lịch), lập trình viên buộc phải sửa `CreateEvent`.

7. **Dòng 102–113 (`PrintClubReport`)** vi phạm **SRP**, **OCP** và **DIP** vì trộn lẫn việc tổng hợp dữ liệu báo cáo, định dạng xuất ra `Console`, và ghi file log. Hậu quả: Muốn xuất sang định dạng CSV, JSON hoặc PDF đều phải sửa trực tiếp method này hoặc thêm các nhánh `if/else` mới.

8. **Dòng 116 (`GetAllClubs`)** vi phạm tính đóng gói và **ISP/DIP** khi trả về trực tiếp `List<Club>` nội bộ thay vì interface chỉ đọc qua abstraction `IClubRepository`. Hậu quả: Code gọi bên ngoài có thể tự ý `Add`/`Clear` trực tiếp vào danh sách gốc, phá vỡ tính toàn vẹn dữ liệu và khiến lớp gọi phụ thuộc vào cấu trúc lưu trữ cụ thể.

## Hướng khắc phục sau refactor

| Thành phần mới | Nguyên tắc áp dụng | Vai trò |
| --- | --- | --- |
| `Club`, `Event`, `Member` | SRP | Đóng gói quy tắc nghiệp vụ cốt lõi của từng đối tượng domain. |
| `IClubRepository`, `InMemoryClubRepository`, `LoggingClubRepository` | SRP, ISP, DIP | Tách lớp lưu trữ dữ liệu khỏi service; thêm ghi log bằng Decorator. |
| `IAppLogger`, `FileAppLogger` | DIP | Trừu tượng hóa việc ghi log khỏi `File`. |
| `INotificationService`, `INotificationServiceFactory` | OCP, DIP | Tách kênh gửi thông báo và chọn kênh động bằng Factory. |
| `ClubService`, `EventService`, `ReportService` | SRP, OCP, DIP | Mỗi service phụ trách đúng một nhóm nghiệp vụ, chỉ nhận dependency qua constructor. |
| `IEventObserver` (`EmailNotifier`, `LogNotifier`) | OCP | Tách phản ứng khi tạo sự kiện ra khỏi `EventService` bằng Observer. |
| `IReportStrategy` (`ConsoleReportStrategy`, `CsvReportStrategy`) | OCP | Cho phép thay đổi định dạng báo cáo tại runtime bằng Strategy. |
