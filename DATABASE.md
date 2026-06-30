# Описание на базата данни — Personal Finance Tracker

Базата данни е реализирана с **MySQL 8.0** чрез **Entity Framework Core 9** (Code-First, Migrations).  
ORM provider: `Pomelo.EntityFrameworkCore.MySql`.

---

## Таблици

### `users` (ASP.NET Core Identity)

Управлява се автоматично от ASP.NET Core Identity (`IdentityDbContext<ApplicationUser>`).  
Разширена с допълнително поле `FullName`.

| Колона | Тип | Описание |
|--------|-----|----------|
| `Id` | `varchar(255)` | PK — GUID генериран от Identity |
| `FullName` | `varchar(100)` | Пълно име на потребителя |
| `UserName` | `varchar(256)` | Потребителско име |
| `NormalizedUserName` | `varchar(256)` | Нормализирано (за търсене) |
| `Email` | `varchar(256)` | Имейл адрес |
| `NormalizedEmail` | `varchar(256)` | Нормализиран имейл |
| `EmailConfirmed` | `tinyint(1)` | Потвърден ли е имейлът |
| `PasswordHash` | `longtext` | Хеш на паролата (BCrypt) |
| `SecurityStamp` | `longtext` | Токен за сигурност |
| `ConcurrencyStamp` | `longtext` | Токен за конкурентност |

> Останалите Identity таблици (`roles`, `user_roles`, `user_claims`, `user_logins`, `user_tokens`, `role_claims`) се създават автоматично, но не се използват активно в проекта.

---

### `accounts`

Финансови сметки на потребителя.

| Колона | Тип | Описание |
|--------|-----|----------|
| `Id` | `int` | PK, auto-increment |
| `UserId` | `varchar(255)` | FK → `users.Id` (CASCADE DELETE) |
| `Name` | `varchar(100)` | Название на сметката |
| `Type` | `int` | Тип: `0` = Cash, `1` = Bank, `2` = CreditCard, `3` = Savings |
| `Balance` | `decimal(18,2)` | Текущ баланс (обновява се автоматично при транзакция) |
| `Currency` | `varchar(3)` | Валута (напр. `BGN`, `EUR`, `USD`) |
| `CreatedAt` | `datetime` | Дата и час на създаване |

**Релации:**
- `UserId` → `users.Id` — CASCADE DELETE (изтриването на потребител изтрива всичките му сметки)

---

### `categories`

Категории за транзакции — системни (по подразбиране) и потребителски.

| Колона | Тип | Описание |
|--------|-----|----------|
| `Id` | `int` | PK, auto-increment |
| `Name` | `varchar(50)` | Название на категорията |
| `Icon` | `varchar(10)` | Emoji иконка |
| `Type` | `int` | `0` = Income, `1` = Expense |
| `IsDefault` | `tinyint(1)` | `1` = системна категория (не може да се изтрие) |
| `UserId` | `varchar(255)` | FK → `users.Id`, nullable — `NULL` за системни категории |

**Уникален индекс:** `(UserId, Name)` — уникалност на имената в рамките на потребителя.  
**Релации:**
- `UserId` → `users.Id` — nullable (системните категории нямат собственик)
- Транзакциите имат RESTRICT delete — категория с транзакции не може да се изтрие

**Системни категории (seed данни):**

| Id | Название | Икона | Тип |
|----|----------|-------|-----|
| 1 | Храна | 🍔 | Expense |
| 2 | Наем | 🏠 | Expense |
| 3 | Транспорт | 🚗 | Expense |
| 4 | Забавление | 🎬 | Expense |
| 5 | Здраве | 💊 | Expense |
| 6 | Облекло | 👕 | Expense |
| 7 | Комунални услуги | 💡 | Expense |
| 8 | Друго (разход) | 📦 | Expense |
| 9 | Заплата | 💼 | Income |
| 10 | Бонус | 🎁 | Income |
| 11 | Инвестиции | 📈 | Income |
| 12 | Друго (приход) | 💰 | Income |
| 99 | Превод | ↔ | Expense |

> Категория `Превод` (Id = 99) се присвоява автоматично от системата на всички Transfer транзакции.

---

### `transactions`

Финансови движения — приходи, разходи и преводи между сметки.

| Колона | Тип | Описание |
|--------|-----|----------|
| `Id` | `int` | PK, auto-increment |
| `UserId` | `varchar(255)` | FK → `users.Id` |
| `AccountId` | `int` | FK → `accounts.Id` — изходна сметка |
| `CategoryId` | `int` | FK → `categories.Id`, nullable (null само временно при превод) |
| `ToAccountId` | `int` | FK → `accounts.Id`, nullable — целева сметка при превод |
| `Amount` | `decimal(18,2)` | Сума на транзакцията (винаги положително число) |
| `Type` | `int` | `0` = Income, `1` = Expense, `2` = Transfer |
| `Note` | `varchar(500)` | Бележка (незадължително) |
| `Date` | `date` | Дата на транзакцията |
| `CreatedAt` | `datetime` | Дата и час на записа |

**Релации:**
- `UserId` → `users.Id`
- `AccountId` → `accounts.Id` (CASCADE DELETE)
- `CategoryId` → `categories.Id` — RESTRICT DELETE
- `ToAccountId` → `accounts.Id` — RESTRICT DELETE (предпазва от случайно каскадно изтриване)

**Бизнес правила:**
- При **Income**: балансът на `AccountId` се увеличава с `Amount`
- При **Expense**: балансът на `AccountId` се намалява с `Amount`
- При **Transfer**: балансът на `AccountId` се намалява, балансът на `ToAccountId` се увеличава — двете операции са в обща database транзакция
- Кредитни карти (`AccountType.CreditCard`) могат да имат отрицателен баланс
- Сметки от тип Cash, Bank, Savings не позволяват разход над наличния баланс

---

### `budgets`

Месечни бюджетни лимити по категория.

| Колона | Тип | Описание |
|--------|-----|----------|
| `Id` | `int` | PK, auto-increment |
| `UserId` | `varchar(255)` | FK → `users.Id` |
| `CategoryId` | `int` | FK → `categories.Id` |
| `MonthlyLimit` | `decimal(18,2)` | Месечен лимит за разходи |
| `Month` | `int` | Месец (1–12) |
| `Year` | `int` | Година |

**Уникален индекс:** `(UserId, CategoryId, Month, Year)` — един бюджет на категория на месец на потребител.  
**Релации:**
- `UserId` → `users.Id` (CASCADE DELETE)
- `CategoryId` → `categories.Id`

---

## Диаграма на релациите

```
users
 ├── accounts        (1:N, CASCADE DELETE)
 ├── transactions    (1:N)
 ├── budgets         (1:N, CASCADE DELETE)
 └── categories      (1:N, nullable — само потребителски категории)

accounts
 └── transactions    (1:N чрез AccountId; 0..N чрез ToAccountId)

categories
 ├── transactions    (1:N, RESTRICT DELETE)
 └── budgets         (1:N)
```

---

## Миграции

Схемата се управлява с EF Core Code-First Migrations:

```bash
# Прилагане на миграциите
dotnet ef database update --project PFT
```

При първо стартиране базата се създава автоматично и се зареждат системните категории (seed данни).