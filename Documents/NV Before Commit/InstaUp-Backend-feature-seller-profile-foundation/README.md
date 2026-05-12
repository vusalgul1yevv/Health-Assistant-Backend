# InstaUp Backend

InstaUp layihəsinin backend hissəsi üçün foundation. Bu layihə Clean Architecture və Modular Monolith prinsipləri əsasında qurulmuşdur.

## Memarlıq (Architecture)

- **Modular Monolith Foundation**: Gələcəkdə Auth, Products, Orders, Payments kimi modullar əlavə olunacaq.
- **Clean Architecture**:
  - `InstaUp.Api`: Giriş nöqtəsi (REST API).
  - `InstaUp.Application`: Business logic interfeysləri.
  - `InstaUp.Domain`: Core entity-lər və domain logic.
  - `InstaUp.Infrastructure`: Persistence (EF Core, PostgreSQL) və xarici servislər.
  - `InstaUp.Contracts`: DTO-lar və müqavilələr.

## Texnologiyalar

- C# 13 / .NET 9
- ASP.NET Core Web API
- PostgreSQL 16
- EF Core (Code First)
- Docker & Docker Compose
- Swagger (Development environment-də)

## Project Structure

```text
InstaUp.slnx
src/
  InstaUp.Api
  InstaUp.Application
  InstaUp.Domain
  InstaUp.Infrastructure
  InstaUp.Contracts
tests/
  InstaUp.UnitTests
  InstaUp.IntegrationTests
```

## Setup & Run

### 1. Environment Hazırlığı
`.env.example` faylını `.env` olaraq kopyalayın və `POSTGRES_PASSWORD` dəyərini təyin edin.

```bash
cp .env.example .env
```

Local development üçün nümunə `.env`:
```text
POSTGRES_DB=instaup_dev
POSTGRES_USER=admin
POSTGRES_PASSWORD=28Gsj$83_2
POSTGRES_PORT=5432
ASPNETCORE_ENVIRONMENT=Development
ConnectionStrings__DefaultConnection=Host=localhost;Port=5432;Database=instaup_dev;Username=admin;Password=28Gsj$83_2
```

### Run Option A - Local Debug (IDE və ya dotnet run)
Bu üsulda verilənlər bazası Docker-də, API isə lokal maşında işləyir.

1. PostgreSQL-i qaldırın:
   ```bash
   docker compose up -d postgres
   ```
2. API-ni işə salın:
   ```bash
   dotnet restore
   dotnet run --project src/InstaUp.Api
   ```
3. Swagger: [http://localhost:5000/swagger](http://localhost:5000/swagger) (və ya `launchSettings.json`-da olan port)
4. Health Check: [http://localhost:5000/api/health](http://localhost:5000/api/health)

### Run Option B - Full Docker Setup
Bu üsulda həm API, həm də DB Docker container-lərdə işləyir.

1. Sistemi qaldırın:
   ```bash
   docker compose up --build
   ```
2. Swagger: [http://localhost:8080/swagger](http://localhost:8080/swagger)
3. Health Check: [http://localhost:8080/api/health](http://localhost:8080/api/health)

## Verilənlər Bazası Migrations

Yeni entity-lər əlavə etdikdə migration yaratmaq üçün:

```bash
dotnet ef migrations add InitialCreate --project src/InstaUp.Infrastructure --startup-project src/InstaUp.Api
dotnet ef database update --project src/InstaUp.Infrastructure --startup-project src/InstaUp.Api
```

## Production Qeydləri

Production mühitində secret-lər (connection string, şifrələr) environment variable-lar və ya secret management servisləri (AWS Secrets Manager və s.) vasitəsilə verilməlidir.
Məsələn: `ConnectionStrings__DefaultConnection` environment variable-ı ilə override edilməlidir.

---
**Senior Engineer Qeydi:** Bu struktur sadəcə başlanğıc foundation-dır. Heç bir business logic (Auth, Order və s.) hələ əlavə olunmayıb. Komanda üzvləri öz modullarını müvafiq layer-lərdə yaradaraq işə başlaya bilərlər.
