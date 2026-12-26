# Bài tập Ch05 — Authentication và Security: JWT + QR Check-in (starter)

Đề bài đầy đủ: `../de-bai.html`. Rubric: `../rubric.html`. Đánh giá HĐ1.3 (Bài tập chương), CLO2, CLO4, CLO5, CLO7.

## Cấu hình secret và chạy thử

```bash
# 1. Khởi động PostgreSQL 16 (yêu cầu đã cài Docker)
docker compose up -d postgres

# 2. Thiết lập JWT secret (tối thiểu 32 bytes) bằng user-secrets
dotnet user-secrets set "JwtSettings:Secret" "chuoi-ngau-nhien-it-nhat-32-ky-tu-abcdef" --project EduHub.API

# 3. Build, chạy unit test và khởi chạy API
dotnet build
dotnet test
dotnet run --project EduHub.API
```

Có thể thay user-secrets bằng biến môi trường `JwtSettings__Secret` (xem `.env.example`). Không commit secret thật lên GitHub.

Swagger UI có sẵn tại `/swagger` và hỗ trợ nút `Authorize` (dán access token không cần tiền tố `Bearer`).

Tài khoản mẫu được seed bởi `DbSeeder`:
- `admin@eduhub.local` (vai trò `Admin`)
- `member@eduhub.local` (vai trò `Member`)
- `organizer@eduhub.local` (vai trò `Member`, có claim `permission = qr.issue`)

## Trả lời câu hỏi lý thuyết

### Nhiệm vụ 4 — Vì sao QR check-in cần chữ ký?

Payload QR chỉ được mã hóa Base64URL (có thể đọc và chỉnh sửa dễ dàng), không phải mã hóa bí mật. Chữ ký HMAC-SHA256 đảm bảo tính toàn vẹn và xác thực nguồn gốc: chỉ server biết secret key mới tạo được chữ ký hợp lệ tương ứng với `{ eventId, issuedAt }`. Nhờ đó, server phát hiện ngay nếu payload bị chỉnh sửa và đảm bảo thời điểm phát hành `issuedAt` đáng tin cậy để kiểm tra hạn 15 phút. Nếu không có chữ ký, kẻ tấn công chỉ cần giải mã Base64URL, tự thay `eventId` bằng sự kiện khác hoặc sửa `issuedAt` sang thời điểm tương lai/hiện tại, rồi mã hóa lại để tạo QR giả và check-in trái phép.

### Nhiệm vụ 5 — Câu hỏi về CSRF và CORS

- **(a)** Trình duyệt tự động đính kèm cookie vào mọi request cross-site, nên kẻ tấn công có thể lợi dụng phiên đăng nhập có sẵn để gửi request giả mạo (CSRF). Ngược lại, JWT gửi qua header `Authorization: Bearer <token>` phải được JavaScript chủ động đọc và gắn vào request; trình duyệt không tự gửi header này từ một trang web khác, nên API ít bị tấn công CSRF hơn nhiều.
- **(b)** `AllowAnyOrigin` cho phép bất kỳ website nào trên Internet gửi request đọc dữ liệu từ API. Khi kết hợp với cơ chế xác thực bằng token hoặc thông tin nhạy cảm, nó mở rộng bề mặt tấn công cross-origin, dễ gây rò rỉ dữ liệu nếu người dùng truy cập trang độc hại và làm mất tác dụng lớp bảo vệ nguồn gốc (origin allowlist) của CORS.

## Danh sách TODO đã hoàn thành

Mỗi `// TODO x.y` trong mã nguồn thuộc một nhiệm vụ của đề bài:

| Nhiệm vụ | TODO | Nằm ở |
|---|---|---|
| 1. Argon2id | 1.1 đến 1.6 | `EduHub.Infrastructure/Auth/Argon2PasswordHasher.cs` |
| | 1.7, 1.8 | `EduHub.API/Program.cs` |
| 2. JWT access + refresh | 2.1 đến 2.3 | `EduHub.Infrastructure/Auth/JwtTokenService.cs` |
| | 2.4 đến 2.6 | `EduHub.Application/Auth/LoginCommand.cs` |
| | 2.7 đến 2.11 | `EduHub.Application/Auth/RefreshCommand.cs` |
| | 2.12, 2.13 | `EduHub.API/Controllers/AuthController.cs` |
| | 2.14 | `EduHub.API/Program.cs` |
| 3. Identity, role, claim, Policy | 3.1 đến 3.3 | `EduHub.Infrastructure/Persistence/Repositories.cs` |
| | 3.4, 3.5 | `EduHub.API/Security/Policies.cs` |
| | 3.6 đến 3.9 | `ClubsController.cs`, `EventsController.cs` |
| | 3.10, 3.11 | `EduHub.API/Program.cs` |
| 4. QR check-in | 4.1 đến 4.6 | `EduHub.Infrastructure/Auth/QrTokenService.cs` |
| | 4.7 đến 4.11 | `EduHub.Application/CheckIns/CheckInService.cs` |
| 5. CORS, HTTPS, secret | 5.1 đến 5.3 | `EduHub.API/Program.cs` |
| 6. Test | 6.1 đến 6.9 | `EduHub.Tests/` |

## Đã viết sẵn (không cần sửa)

- Entity `Club`, `Event`, `Registration`, `CheckIn`, `RefreshToken`; `IdentityDbContext`, seed 3 tài khoản mẫu
- `RefreshTokens.Hash` (băm SHA-256 refresh token), `IssueAsync` (phát cặp token), `IdentityArgon2Hasher` (cầu nối Argon2id cho Identity)
- Rate limiting cho đăng nhập và check-in, Swagger có nút Authorize
- Lớp hỗ trợ test: `ManualClock` (đồng hồ giả), `InMemoryRefreshTokenStore`, `TestAccounts`

## Quy ước nộp bài

Nhánh `ch05/<MSSV>`, commit theo Conventional Commits viết bằng tiếng Anh, mở Pull Request về `main` và tag giảng viên.

![alt text](image.png)