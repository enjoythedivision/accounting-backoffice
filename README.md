# Accounting Back Office

An employee-facing client and monthly-fee back office. The solution is split into a .NET 10 Web API and a React/Vite frontend. The API uses ASP.NET Core Identity, Entity Framework Core, and PostgreSQL through Npgsql. Neon PostgreSQL is the hosted database; local PostgreSQL can also be used.

## Repository layout

- `backend/Accounting.BackOffice.Api/` — Web API, Identity, EF Core models/migrations, repositories, and services.
- `frontend/` — React single-page app built with Vite and JavaScript.
- `Accounting.BackOffice.slnx` — .NET solution.

The frontend development server proxies `/api` requests to the API. A frontend production build is emitted into the API's ignored `wwwroot/` directory, so the API can serve the UI and API on the same origin.

## Finding your way around

Start with `frontend/src/App.jsx`. It checks whether you are signed in, then shows the login page or the client workspace.

| Frontend file or folder | What belongs here |
| --- | --- |
| `main.jsx` | Starts React and renders `App`. |
| `App.jsx` | Current session, sign-in/sign-out, and choosing the page. |
| `pages/LoginPage.jsx` | Login screen, form submission, and login errors. |
| `pages/ClientsPage.jsx` | Loading, adding, and archiving clients; assembling the client screen. |
| `components/Header.jsx` | App name, employee email, and sign-out button. |
| `components/ClientForm.jsx` | Add-client fields and submitting state. |
| `components/ClientTable.jsx` | Client rows, fee formatting, and archive buttons. |
| `api.js` | HTTP calls to the backend, cookies, and CSRF tokens. |
| `utils/errors.js` | Converts caught errors into display text. |
| `App.css`, `index.css` | Screen styles and base styles. |

A **page** assembles a screen and loads the data it needs. A **component** renders one part of that screen and receives data and callbacks through props. For example, `ClientsPage` gives `ClientTable` the client list and a function to call when Archive is clicked.

| Backend folder | What belongs here |
| --- | --- |
| `Controllers` | API endpoints: receive a request, call the relevant code, and send a response. |
| `Requests` | Fields React sends to the API, including input validation rules. |
| `Responses` | Fields the API sends back to React. |
| `Models` | Database entities, such as a client or monthly payment. |
| `Repositories` | Database queries and saving changes. |
| `Services` | Business rules, such as creating monthly payments. |
| `Data` | Database configuration and migrations (database schema history). |
| `Filters` | Checks shared by API endpoints, such as validating CSRF tokens. |

`Requests` and `Responses` were previously grouped under `Contracts`. A contract just means the agreed shape of data exchanged by the frontend and backend. For example, `LoginRequest` describes the email and password sent to sign in. These classes are separate from database models so input validation and returned fields can be controlled independently of the stored data.

To follow adding a client, read `ClientForm.jsx` → `ClientsPage.jsx` → `api.js` → `ClientsController.cs` → `ClientRepository.cs`. `ClientRequest` defines the incoming fields; `ClientResponse` defines the result returned to React.

## Requirements

- .NET 10 SDK compatible with `global.json`.
- Node.js 22.12+ and npm.
- PostgreSQL, either local or Neon.

## Configure the database

The API reads `DATABASE_URL` first, then `ConnectionStrings:DefaultConnection`. In Development, it also reads `DATABASE_URL` from the repository-root `.env` or `.env.local` file. Existing process environment variables take priority.

For Neon, use the existing linked project and branch:

```sh
npm ci
npx neon@latest login
npx neon@latest deploy
```

The Neon CLI writes `DATABASE_URL` and `DATABASE_URL_UNPOOLED` to a local env file. These files contain credentials and are ignored by Git. Do not print or commit their contents.

For a local PostgreSQL instance, set a development User Secret:

```sh
dotnet user-secrets set --project backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj \
  "ConnectionStrings:DefaultConnection" \
  "Host=127.0.0.1;Port=5432;Database=accounting_backoffice;Username=accounting_dev;Password=<database-password>"
```

The existing EF migrations are retained under `backend/Accounting.BackOffice.Api/Data/Migrations`. Startup never creates a database or applies migrations.

## Run in development

Restore dependencies once:

```sh
npm ci
npm ci --prefix frontend
dotnet restore Accounting.BackOffice.slnx
```

Start the backend and frontend in separate terminals:

```sh
npm run dev
```

```sh
npm run dev:frontend
```

Open `http://localhost:5173`. The API listens at `http://localhost:5080`.

## Identity and authorization

The API uses Identity cookies for the first-party React app. Unsafe API requests require an antiforgery token, which the frontend obtains from `/api/auth/csrf`. Public registration is not exposed; employee accounts must be provisioned by an administrator. Client API routes require an authenticated employee.

After applying migrations, provision an employee interactively. The password is entered without being echoed or placed in shell history:

```sh
npm run create:employee
```

For a local database configured with User Secrets, run the command through the Development launch profile instead:

```sh
dotnet run --project backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj \
  --launch-profile http -- --create-employee
```

To reset an existing employee's password, run the administrator command:

```sh
npm run reset:employee-password
```

Enter the employee email, then enter and confirm the new password. Password entry is hidden. A successful reset also clears failed login attempts and any account lockout. The new password must meet the configured Identity password requirements. For a database configured with User Secrets, use the Development launch profile command above with `--reset-employee-password` instead of `--create-employee`.

## Build and run

Build the React assets and the API:

```sh
npm run build
```

The API serves the built frontend and API together:

```sh
npm start
```

`npm start` loads the root `.env` or `.env.local` and starts the Release API. Production hosting should inject database credentials through its secret store rather than use local env files.

Check database connectivity without applying migrations:

```sh
npm run check:database
```

For a local PostgreSQL database configured with User Secrets:

```sh
dotnet run --project backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj \
  --launch-profile http -- --check-database
```

Apply pending migrations to the configured database:

```sh
dotnet tool restore
npm run db:update
```

`db:update` uses `DATABASE_URL_UNPOOLED` when available so migrations connect directly. Review migrations and test them against a non-production database before applying them to production.

For local PostgreSQL configured with User Secrets, apply migrations with:

```sh
dotnet ef database update \
  --project backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj \
  -- --environment Development
```
