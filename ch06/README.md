# Ch06 — Testing, Docker và CI/CD (EduHub Production-Ready)

![CI](https://github.com/TrongPhuc118/IN421104-PhatTrienPhanMemHuongDoiTuong/actions/workflows/ci.yml/badge.svg)

Bài tập Ch06 — Testing, Docker và CI/CD: EduHub Production-Ready (HĐ1.3). Mã nguồn EduHub (kế thừa Ch05: JWT, Argon2id, Identity, QR check-in, cùng handler Club, Event, Registration) đã được hoàn thiện đầy đủ unit test, integration test, Dockerfile multi-stage, Docker Compose và GitHub Actions CI/CD.

## Danh sách hoàn thành

### Nhiệm vụ 1 — Unit test (`EduHub.Tests`, coverage từ 50%)

- [x] `Clubs/CreateClubCommandTests.cs`
- [x] `Events/CreateEventCommandTests.cs`
- [x] `Events/CheckInTests.cs`
- [x] `Registrations/RegisterForEventTests.cs`
- [x] Test mẫu `Clubs/GetClubsQueryTests.cs` và các test Ch05 (`Auth/`, `CheckIns/`) đều PASS, không dùng `Skip`.

### Nhiệm vụ 2 — Integration test

- [x] `Integration/ClubsApiTests.cs`: `GET /api/clubs` (200), `POST /api/clubs` (201), `GET /api/clubs/{id}` không tồn tại (404) dùng `ApiFactory` (`WebApplicationFactory<Program>`).

### Nhiệm vụ 3 — Dockerfile

- [x] `EduHub.API/Dockerfile`: multi-stage (`mcr.microsoft.com/dotnet/sdk:10.0-alpine` để restore/publish, `mcr.microsoft.com/dotnet/aspnet:10.0-alpine` làm runtime).

### Nhiệm vụ 4 — Docker Compose

- [x] `docker-compose.yml`: đọc biến từ `.env`, thêm healthcheck cho `postgres` (`pg_isready`) và `api` (`/healthz`), `api` chỉ khởi động khi `postgres` healthy.

### Nhiệm vụ 5 — GitHub Actions

- [x] `.github/workflows/ci.yml`: thêm job `push-image` (`build-test` -> `push-image` lên `ghcr.io/<owner>/eduhub-api` khi push lên `main`).
- [x] Thêm huy hiệu CI vào README.

## Báo cáo độ phủ mã nguồn (Coverlet)

Kết quả chạy `dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage`:

- **Tổng số test:** 39 passed, 0 failed, 0 skipped.
- **Line coverage tổng thể:** **76.74%** (472 / 615 dòng, đạt yêu cầu >= 50%).
  - `EduHub.Domain`: 96.36%
  - `EduHub.Application`: 95.79%
  - `EduHub.Infrastructure`: 71.61%
  - `EduHub.API`: 66.34%

### Các phần chưa được test (hoặc độ phủ thấp)

1. **`EduHub.API.Controllers.EventsController` (0%)**: chưa có integration test cho các endpoint quản lý sự kiện (`GET/POST/DELETE /api/events`), đăng ký sự kiện, tạo mã QR và check-in qua HTTP.
2. **`EduHub.API.Controllers.ClubsController.Delete` (0%)**: chưa có integration test cho endpoint `DELETE /api/clubs/{id}`.
3. **`EduHub.API.Controllers.AuthController` (36.36%)**: mới test endpoint `POST /api/auth/login` qua `ApiFactory`; các endpoint HTTP `Register`, `Refresh`, `Logout` chưa có integration test trực tiếp.
4. **Các Repository trong `EduHub.Infrastructure.Persistence` (0% trên một số lớp)**: `EventRepository`, `RegistrationRepository`, `CheckInRepository`, `ClubRepository.DeleteAsync`, `AccountRepository.CreateMemberAsync` / `FindByIdAsync`, `RefreshTokenStore.RevokeAllAsync` chưa được test tích hợp với database thật (PostgreSQL).
5. **`EduHub.Infrastructure.Auth.IdentityArgon2Hasher` (40%)**: mới phủ phần tạo hash, chưa test nhánh verify password / rehash.

## Cách chạy kiểm tra và Docker Compose

```bash
# Chạy toàn bộ test + đo coverage
dotnet test EduHub.sln --collect:"XPlat Code Coverage" --results-directory ./coverage

# Build Docker image multi-stage
docker build -f EduHub.API/Dockerfile -t eduhub-api .
docker images eduhub-api

# Chạy Docker Compose cho môi trường dev
cp .env.example .env
docker compose up -d --build
curl http://localhost:8080/healthz
# Swagger UI: http://localhost:8080/swagger
```

## Ảnh minh chứng

![Kết quả dotnet test](image.png)
![Kết quả docker compose ps](image-1.png)
![Giao diện Swagger UI](image-2.png)