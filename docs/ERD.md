# Entity Relationship Diagram (ERD)

Veritabanı şeması — Bank Management System.

> Bu diyagram Mermaid formatındadır. GitHub, VS Code (Mermaid Preview eklentisiyle)
> ve [mermaid.live](https://mermaid.live) üzerinde otomatik olarak render edilir.

```mermaid
erDiagram
    USER ||--o{ ACCOUNT : "has"
    USER ||--o{ LOAN : "applies"
    USER ||--o{ VERIFICATION_CODE : "receives"
    ACCOUNT ||--o{ TRANSACTION : "contains"
    ACCOUNT ||--o{ CARD : "has"
    LOAN ||--o{ LOAN_PAYMENT : "has"

    USER {
        int Id PK
        string TCKimlikNo UK "11 digits, unique"
        string FirstName
        string LastName
        string Email
        string Phone UK "unique"
        string PasswordHash "BCrypt"
        string Role "User | Admin"
        bool IsPhoneVerified
        datetime CreatedAt
    }

    ACCOUNT {
        int Id PK
        int UserId FK
        string AccountNumber UK
        string IBAN UK
        decimal Balance "decimal(18,2)"
        string Currency "TRY | USD | EUR"
        bool IsActive
        datetime CreatedAt
    }

    TRANSACTION {
        int Id PK
        int AccountId FK
        string Type "Deposit, Withdrawal, TransferOut, TransferIn, LoanPayment"
        decimal Amount "decimal(18,2)"
        string Description
        int RelatedAccountId FK "nullable, for transfers"
        string RelatedIBAN "nullable"
        datetime CreatedAt
    }

    LOAN {
        int Id PK
        int UserId FK
        string LoanType "Personal | Home | Car | Education"
        decimal Amount "decimal(18,2)"
        decimal InterestRate "decimal(5,2)"
        int TermMonths
        decimal MonthlyPayment
        decimal TotalPayment
        decimal RemainingAmount
        int PaidInstallments
        string Status "Pending | Approved | Rejected | Active | Completed"
        datetime CreatedAt
        datetime ApprovedAt "nullable"
    }

    LOAN_PAYMENT {
        int Id PK
        int LoanId FK
        decimal Amount
        int InstallmentNumber
        datetime PaymentDate
    }

    CARD {
        int Id PK
        int AccountId FK
        string CardNumber UK
        string CardHolderName
        datetime ExpiryDate
        string CVV
        string CardType "Debit | Credit"
        bool IsActive
        decimal CreditLimit "nullable"
        decimal CurrentDebt "nullable"
        datetime CreatedAt
    }

    VERIFICATION_CODE {
        int Id PK
        int UserId FK "nullable"
        string Phone
        string Code "6 digits"
        string Purpose "Registration | PasswordReset"
        datetime ExpiresAt
        bool IsUsed
        datetime CreatedAt
    }
```

## İlişki özeti

| Kaynak tablo | Hedef tablo | Tip | Açıklama |
|---|---|---|---|
| `User` | `Account` | 1 — N | Bir kullanıcının birden fazla hesabı olabilir (TRY, USD vb.) |
| `User` | `Loan` | 1 — N | Kullanıcı birden fazla krediye başvurabilir |
| `User` | `VerificationCode` | 1 — N | Telefon doğrulama / şifre sıfırlama kodları |
| `Account` | `Transaction` | 1 — N | Her hesabın tüm işlem geçmişi |
| `Account` | `Card` | 1 — N | Bir hesapta birden fazla kart olabilir (debit + credit) |
| `Loan` | `LoanPayment` | 1 — N | Kredinin ödeme taksitleri |

## Silme davranışı (DeleteBehavior.Restrict)

Tüm ana ilişkilerde `Restrict` uygulanır — yani bir kullanıcı, hesabı varsa silinemez.
Bu sayede finansal kayıt bütünlüğü korunur. (`VerificationCode` istisna:
kullanıcı silinirse `UserId` null'a çekilir — `SetNull`.)

## Unique index'ler

- `User.TCKimlikNo` — tek TC bir kez kayıt olabilir
- `User.Phone` — aynı telefon iki hesapta kullanılamaz
- `Account.IBAN` ve `Account.AccountNumber`
- `Card.CardNumber`

## Para tipi kolonları

Tüm para alanları `decimal(18,2)` — yuvarlamadan kaynaklanan kuruş hatalarını önler.
Faiz oranı `decimal(5,2)` (örn. `2.99`).
