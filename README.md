# CivicDesk — Complaint Management System

Full-stack Complaint Management System built with **ASP.NET Core 8 Web API**, **Entity Framework Core + SQL Server (LocalDB)**, **JWT Bearer Authentication**, and **React (Vite + JavaScript)**.

---

## Demo Admin Account

Automatically seeded on first startup (configured in `backend/ComplaintSystem.Api/appsettings.json`):
- **Email:** `admin@civicdesk.local`
- **Password:** `Admin@CivicDesk2026!`

> Users can register their own accounts from the **Register** tab on the login page.

---

## 1. Prerequisites (Install Tools)

1. **.NET 8 SDK** (or Visual Studio 2022 v17.8+ with the *ASP.NET and web development* workload, which includes .NET 8 and SQL Server Express LocalDB).
2. **SQL Server LocalDB** (included with Visual Studio 2022) or **SQL Server Express**.
3. **Node.js (v18+ LTS)** and **npm** for the React frontend.
4. **VS Code** (for the `frontend` folder).

---

## 2. Backend Setup (Visual Studio 2022)

### Step A — Open the Solution
1. Open `backend/ComplaintSystem.sln` in **Visual Studio 2022**.
2. In **Solution Explorer**, right-click **ComplaintSystem.Api** and select **Set as Startup Project**.

### Step B — Update the Connection String (if needed)
Open `backend/ComplaintSystem.Api/appsettings.json`:
- For **Visual Studio LocalDB** (works out of the box on Windows):
  ```json
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ComplaintSystemDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  ```
- For **SQL Server Express**, change `Server=(localdb)\\mssqllocaldb` to `Server=localhost\\SQLEXPRESS`.

### Step C — Apply EF Core Migrations (`Update-Database`)
1. In Visual Studio, open **Tools > NuGet Package Manager > Package Manager Console**.
2. Set **Default project** in the dropdown at the top of the console to `ComplaintSystem.Infrastructure`.
3. Run:
   ```powershell
   Update-Database
   ```
   This applies two migrations (`InitialCreate` and `AddComplaintLogs`) and creates the `ComplaintSystemDb` database with the `Users`, `Complaints` and `ComplaintLogs` tables.
   If you already ran the first version of this project, only the new `AddComplaintLogs` migration is applied and your existing data is kept.

### Step D — Run the API
1. Select the **`http`** launch profile (`http://localhost:5000`) next to the green **Run** button (or press **F5**).
2. Swagger UI will open automatically at `http://localhost:5000/swagger`, and the demo Admin account will be seeded automatically.

---

## 3. Frontend Setup (VS Code)

1. Open the `frontend` folder in **VS Code**.
2. Verify `.env` contains the exact backend API URL:
   ```env
   VITE_API_URL=http://localhost:5000/api
   ```
3. Open a terminal in VS Code and run:
   ```bash
   npm install
   npm run dev
   ```
   (`react-dom` is listed in `package.json`, so `npm install` works without extra steps.)
4. Open `http://localhost:5173` in your browser.

---

## 4. CORS Port Settings

- Backend CORS policy in `backend/ComplaintSystem.Api/appsettings.json` allows `http://localhost:5173`:
  ```json
  "Cors": {
    "AllowedOrigin": "http://localhost:5173"
  }
  ```
- If Vite starts on a different port (e.g., `5174`), update `Cors:AllowedOrigin` in `appsettings.json` and restart the API.
- If you run the API on HTTPS (`https://localhost:7001`), update `VITE_API_URL=https://localhost:7001/api` in `frontend/.env` and restart `npm run dev`.

---

## 5. How to Test Endpoints in Swagger

1. Start the API and open `http://localhost:5000/swagger`.
2. **Register a User**: Expand `POST /api/auth/register`, click **Try it out**, submit `fullName`, `email`, `password` -> copy the `token` from the response.
3. **Authorize**: Click the green **Authorize** button at the top right of Swagger, paste the JWT token into the box, and click **Authorize**.
4. **Submit a Complaint**: Call `POST /api/complaints` -> returns `201 Created` with auto-generated `CMP-YYYY-0001` and status `Pending`.
5. **View Own Complaints**: Call `GET /api/complaints/mine` -> returns only your complaints.
6. **Test Admin Workflow**: Call `POST /api/auth/login` with `admin@civicdesk.local` / `Admin@CivicDesk2026!`, copy the Admin token into **Authorize**, call `GET /api/complaints`, and update status using `PATCH /api/complaints/{id}/status` (`In Progress`, then `Resolved`).

---

## 6. Complaint History and Admin Comments

Every complaint has a **history** (timeline) stored in one add-only table, `ComplaintLogs`. Rows are never edited or deleted.

| Column | Meaning |
|---|---|
| `ActionDate` | When it happened (server time, UTC) |
| `ComplaintNumber` | The complaint, e.g. `CMP-2026-0001` |
| `SubmittedBy` | Name of the user who sent the complaint |
| `ActionType` | `Submitted`, `Comment` or `Status Change` |
| `ActionBy` | Who did the action (the user for `Submitted`, an admin otherwise) |
| `Details` | The subject, the comment text, or e.g. `Pending → In Progress` |
| `ComplaintId`, `ActionByUserId` | Links to the `Complaints` and `Users` tables (kept for data safety) |

**Rules**
- Submitting a complaint writes a `Submitted` row; every status change writes a `Status Change` row. The complaint and its log row are saved together in one database save.
- Only an **Admin** can add a comment, and comments work in **every status** (Pending, In Progress, Resolved).
- A comment is required, trimmed, and at most **1000 characters** (checked in React, in the DTO and in the service).
- The complaint's **owner** and any **Admin** can read the history. Another user gets `403`, no token gets `401`, an unknown complaint gets `404`.
- The author and the time are taken from the login token and the server clock, never from the client.

**New endpoints**

| Method and path | Who | Purpose |
|---|---|---|
| `POST /api/complaints/{id}/comments` | Admin | Add a comment (body: `{ "text": "..." }`, returns `201`) |
| `GET /api/complaints/{id}/timeline` | Owner or Admin | The complaint's history, oldest first |

**Frontend:** the Admin details popup shows the **History** and an **Add Comment** box; the User details popup shows the History only.

### Reading the log in SQL Server

In Visual Studio open **View > SQL Server Object Explorer**, right-click `ComplaintSystemDb` > **New Query**:

```sql
-- Whole log, grouped by complaint
SELECT ActionDate, ComplaintNumber, SubmittedBy, ActionType, ActionBy, Details
FROM ComplaintLogs
ORDER BY ComplaintNumber, ActionDate;

-- One complaint
SELECT ActionDate, ActionType, ActionBy, Details
FROM ComplaintLogs
WHERE ComplaintNumber = 'CMP-2026-0001'
ORDER BY ActionDate;
```

### Optional: history for complaints created before this feature

Run once (it skips complaints that already have a `Submitted` row):

```sql
INSERT INTO ComplaintLogs (ActionDate, ComplaintNumber, SubmittedBy, ActionType, ActionBy, Details, ComplaintId, ActionByUserId)
SELECT c.SubmissionDate, c.ComplaintNumber, u.FullName, 'Submitted', u.FullName, c.Subject, c.Id, u.Id
FROM Complaints c
JOIN Users u ON u.Id = c.SubmittedByUserId
WHERE NOT EXISTS (SELECT 1 FROM ComplaintLogs l WHERE l.ComplaintId = c.Id AND l.ActionType = 'Submitted');
```

### Testing the new feature in Swagger

1. Log in as a user, `POST /api/complaints`, then `GET /api/complaints/{id}/timeline` -> one `Submitted` row.
2. Log in as admin, `POST /api/complaints/{id}/comments` with `{ "text": "Received." }` -> `201`.
3. Same call as a normal user -> `403`; with no token -> `401`; with empty text -> `400`; unknown id -> `404`.
4. `PATCH /api/complaints/{id}/status` -> the timeline gains a `Status Change` row.
5. `GET .../timeline` as a different user -> `403`.
