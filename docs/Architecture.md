# Mimari Şema — Bank Management System

Proje üç katmandan oluşur: **React frontend → ASP.NET Core API → MSSQL**.
Aşağıdaki diyagramlar Mermaid formatındadır ve GitHub'da otomatik render olur.

---

## 1. Üst seviye sistem şeması

```mermaid
flowchart LR
    subgraph Client["Tarayıcı"]
        UI["React + Vite SPA<br/>(bank-frontend)"]
    end

    subgraph Server["ASP.NET Core 9 Web API (BankAPI)"]
        MW["Middleware Pipeline<br/>ErrorHandling → CORS → Auth"]
        CTRL["Controllers<br/>(9 adet)"]
        SVC["Services<br/>(Business logic)"]
        EF["EF Core 9<br/>BankDbContext"]
    end

    subgraph External["Harici servisler"]
        MAIL["Gmail SMTP<br/>(doğrulama kodu)"]
        FX["exchangerate.host<br/>(döviz kurları)"]
    end

    DB[("MSSQL<br/>BankManagementDB")]

    UI -- "HTTPS / JSON + JWT" --> MW
    MW --> CTRL
    CTRL --> SVC
    SVC --> EF
    EF --> DB
    SVC --> MAIL
    SVC --> FX
```

---

## 2. Backend iç mimari (katmanlar)

```mermaid
flowchart TB
    subgraph Controllers["Controllers — HTTP endpoint'leri"]
        AuthC[AuthController]
        UserC[UserController]
        AccC[AccountController]
        TrfC[TransferController]
        LoanC[LoanController]
        CardC[CardController]
        DashC[DashboardController]
        AdminC[AdminController]
        FxC[ExchangeRateController]
    end

    subgraph Services["Services — iş kuralları"]
        AuthS[AuthService<br/>JWT + BCrypt]
        UserS[UserService]
        AccS[AccountService]
        TrfS[TransferService<br/>DB transaction]
        LoanS[LoanService<br/>DB transaction]
        CardS[CardService]
        DashS[DashboardService]
        AdminS[AdminService]
        EmailS[GmailEmailService]
        FxS[ExchangeRateService<br/>HttpClient]
    end

    subgraph Data["Data / Entities"]
        Ctx[BankDbContext]
        Ent["Entities<br/>(User, Account, Loan, ...)"]
        Seed[SeedData]
    end

    subgraph Cross["Cross-cutting"]
        Mw[ErrorHandlingMiddleware]
        Helpers["ApiResponse<br/>IbanGenerator<br/>UserClaimsHelper"]
        DTOs["DTOs + DataAnnotations"]
    end

    Controllers -->|DTO| Services
    Services --> Ctx
    Ctx --> Ent
    Services -.-> Helpers
    Controllers -.-> DTOs
    Mw -.->|wraps| Controllers
```

---

## 3. Tipik istek akışı — Para Transferi

```mermaid
sequenceDiagram
    autonumber
    actor U as Kullanıcı
    participant R as React<br/>(Transfer.jsx)
    participant Api as TransferController<br/>POST /api/transfer
    participant Svc as TransferService
    participant Db as MSSQL

    U->>R: Tutar + hedef IBAN girer
    R->>Api: POST /api/transfer + JWT
    Api->>Api: [Authorize] + DTO validation
    Api->>Svc: Transfer(userId, request)

    Svc->>Db: Gönderen hesabı getir (userId eşleşmeli)
    Svc->>Db: Alıcı hesabı getir (IBAN)
    Svc->>Svc: Bakiye / aynı hesap / sıfır kontrolü

    Note over Svc,Db: BEGIN TRANSACTION
    Svc->>Db: Balance güncelle (gönderen -)
    Svc->>Db: Balance güncelle (alıcı +)
    Svc->>Db: TransferOut + TransferIn kayıt ekle
    Svc->>Db: SaveChanges + COMMIT

    alt Hata
        Svc->>Db: ROLLBACK
        Svc-->>Api: ApiResponse.Fail
    else Başarılı
        Svc-->>Api: ApiResponse.Ok
    end

    Api-->>R: 200 / 400 JSON
    R-->>U: Toast bildirim
```

---

## 4. Kimlik doğrulama akışı

```mermaid
sequenceDiagram
    autonumber
    actor U as Kullanıcı
    participant R as React
    participant Api as AuthController
    participant Svc as AuthService
    participant Email as GmailEmailService
    participant Db as MSSQL

    U->>R: Kayıt formu + e-posta
    R->>Api: POST /api/auth/send-code
    Api->>Svc: SendVerificationCode(phone, email)
    Svc->>Db: VerificationCode kaydı oluştur
    Svc->>Email: SendEmailAsync(code)
    Email-->>U: 6 haneli kod (e-posta)

    U->>R: Kodu + bilgileri girer
    R->>Api: POST /api/auth/register
    Api->>Svc: Register(request)
    Svc->>Db: BEGIN TRANSACTION
    Svc->>Db: User + Account + Card oluştur
    Svc->>Db: COMMIT
    Svc->>Svc: JWT üret (24 saat geçerli)
    Svc-->>R: { token, fullName, role }
    R->>R: localStorage'a token yaz
```

---

## 5. Teknoloji yığını

| Katman | Teknoloji |
|---|---|
| Frontend | React 19, Vite, React Router, Axios, React-Toastify |
| Backend | ASP.NET Core 9 Web API, C# 13 |
| ORM | Entity Framework Core 9 (Code-First + Migrations) |
| Veritabanı | Microsoft SQL Server |
| Kimlik | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`) |
| Şifre | BCrypt.Net-Next |
| Doğrulama kodu | Gmail SMTP (System.Net.Mail) |
| Döviz kuru | HttpClient → exchangerate.host |
| Dokümantasyon | Swagger / OpenAPI (Swashbuckle) |
| Test | xUnit + EF InMemory (18 unit test) |

---

## 6. Klasör yapısı

```
BankManagementSystem/
├── BankAPI/                  → ASP.NET Core Web API
│   ├── Controllers/          → HTTP endpoint'leri (9)
│   ├── Services/             → İş mantığı (10)
│   ├── Data/                 → DbContext + SeedData
│   ├── Entities/             → Veritabanı modelleri (7)
│   ├── DTOs/                 → İstek/yanıt objeleri + validation
│   ├── Helpers/              → ApiResponse, IbanGenerator, UserClaimsHelper
│   ├── Middleware/           → ErrorHandlingMiddleware
│   ├── Migrations/           → EF Core migration dosyaları
│   ├── appsettings.json      → Production config (placeholder)
│   ├── appsettings.Development.json
│   ├── appsettings.Production.json
│   └── Program.cs            → DI + Pipeline + CORS
│
├── BankAPI.Tests/            → xUnit test projesi
│   ├── TestHelpers.cs        → InMemory DB + fake servisler
│   ├── AuthServiceTests.cs   → 6 test
│   ├── TransferServiceTests.cs → 6 test
│   └── LoanServiceTests.cs   → 6 test
│
├── bank-frontend/            → React + Vite SPA
│   ├── src/
│   │   ├── components/       → Layout, Navbar, ProtectedRoute
│   │   ├── pages/            → 11 sayfa (Login, Dashboard, Transfer, ...)
│   │   ├── services/api.js   → Axios instance + VITE_API_URL
│   │   ├── context/          → Auth / Language / Theme
│   │   └── main.jsx
│   ├── .env.example
│   └── vite.config.js
│
└── docs/
    ├── ERD.md                → Veritabanı şeması
    └── Architecture.md       → Bu dosya
```

---

## 7. Güvenlik

- JWT token 24 saat geçerli, `[Authorize]` attribute'ü ile endpoint'ler korunur
- Şifreler BCrypt ile hash'lenir (plaintext olarak asla saklanmaz)
- DTO'lar DataAnnotations ile otomatik validate edilir
- Kritik finansal işlemler DB transaction içinde çalışır
- Secrets environment variable'dan okunur (`Jwt__Key`, `Email__AppPassword`, `ConnectionStrings__DefaultConnection`)
- CORS sadece yapılandırmada tanımlı origin'lere izin verir
- Global exception middleware stack trace'i client'a sızdırmaz (production'da)
