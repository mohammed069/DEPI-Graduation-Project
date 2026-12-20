# Missing Persons & Lost and Found Platform

A full-stack web application built with **ASP.NET Core MVC (.NET 10)** and **SQL Server** to help users report missing or found persons and lost or found items, discover automated potential matches, and communicate securely to reunite families and return belongings.

---

## Key Features

- **Authentication & Role-Based Authorization:** Powered by **ASP.NET Core Identity** with `int` primary keys supporting `Admin` and `User` roles, automatic database migration, and default admin seeding.
- **Lost & Found Reports:** Full CRUD for `Lost` and `Found` reports covering both **Persons** and **Items** (using 1:1 extension tables), with search/filtering by type, category, and city, pagination, and validated multi-image uploads (up to 5 images per report with a primary image selector).
- **Interactive Maps (Leaflet.js):** Pick report coordinates (`Latitude`/`Longitude`) by clicking or dragging a pin on OpenStreetMap, use browser geolocation, view pins on report details pages, and configure a visual alert radius on the user's location preferences map.
- **Automated Matching Engine:** Every newly created report automatically triggers weighted matching against active opposite-type reports (threshold `>= 50%`):
  - **Description & Attributes:** 35% (serial number, category, brand, model, color / name, age, gender, hair & eye color)
  - **Location Distance:** 30% (Haversine distance calculation via coordinates, or city match)
  - **Event Date Proximity:** 20%
  - **Image Hash Similarity:** 15%
- **Match-Based Chat & Notifications:** Accepting a match updates both reports to `Matched` and unlocks a private 1:1 conversation. Users receive in-app notifications for new matches and incoming messages with an unread counter dropdown in the navigation bar.
- **User Profile & KYC Verification:** Users can edit their profile and photo, set notification radius preferences, and submit identity verification documents (`National ID` / `Passport`).
- **Admin Dashboard & Moderation:** Protected area for admins to view platform statistics, approve/reject KYC verification requests, review flagged reports, and manage hierarchical item categories (`ParentCategoryId`).

---

## Architecture

The solution follows a clean **3-Layer Architecture**:

```text
Lost&Found-App/
├── Database/
│   ├── LostFound_DDL.sql            # Schema & tables
│   ├── LostFound_Constraints.sql    # Foreign keys, checks & indexes
│   └── LostFound_Data.sql           # Seed / demo data
└── Application/
    ├── MissingPersons.slnx
    ├── MissingPersons.DAL/          # Entities, LostFoundContext, Migrations & 8 Repositories
    ├── MissingPersons.BLL/          # DTOs, FluentValidation, Result<T> Pattern & 8 Services
    └── MissingPersons.MVC/          # Controllers, ViewModels, Razor Views, Helpers & TagHelpers
```

---

## Tech Stack

- **Backend:** .NET 10, ASP.NET Core MVC, C#
- **Data Access:** Entity Framework Core, SQL Server
- **Security:** ASP.NET Core Identity (`int` key)
- **Validation:** FluentValidation
- **Frontend:** Razor Views, Bootstrap 5, Leaflet.js (OpenStreetMap), jQuery Validation
- **Source Control:** Git & GitHub

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server / SQL Server Express
- Visual Studio 2022/2026 (or VS Code)

### 1. Set Up the Database
Open **SQL Server Management Studio (SSMS)** and execute the scripts inside `Database/` **in this exact order**:
1. `LostFound_DDL.sql`
2. `LostFound_Constraints.sql`
3. `LostFound_Data.sql`

### 2. Configure the Connection String
Update `DefaultConnection` in `Application/MissingPersons.MVC/appsettings.json` to match your local SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=LostFound;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Run the Application
From the terminal inside `Application/MissingPersons.MVC` (or press `F5` in Visual Studio):

```bash
dotnet restore
dotnet run
```

On startup, `DatabaseMigrator` automatically applies the Identity migration, creates the `Admin` and `User` roles, and seeds the default admin account.

---

## Default Admin Account

- **Email:** `admin@lostfound.com`
- **Password:** `Admin@123`

---

## Team

Developed as a graduation project under the **Digital Egypt Pioneers Initiative (DEPI)** — **Full Stack .NET Track**, supported by the Ministry of Communications and Information Technology (MCIT), Egypt.

- **Mohammed Elshafey**
- **Samia Ashraf**
- **Naglaa Haitham**
- **Amany Ahmed**
- **Omar Tarek**