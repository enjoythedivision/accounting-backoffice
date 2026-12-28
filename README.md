A private back-office application for managing client records, monthly payments, billing years, and notes.

## Technology

- ASP.NET Core and Entity Framework Core
- SQL Server
- React and Vite
- Docker
- GitHub Actions and Azure Container Apps

## Local development

1. Configure the `DefaultConnection` connection string for a local SQL Server in user secrets or environment variables.
2. Start the API from `backend` with `dotnet run`.
3. In another terminal, start the frontend from `frontend` with `npm ci` and `npm run dev`.

Database migrations are managed separately and are not applied automatically by the deployment workflow.
Manual sign-in and payment-audit request examples are in [`backend/Security.http`](backend/Security.http); use only disposable local test accounts.

## Production operations

### Database migrations

The current security update adds the `MonthlyPaymentAudits` table. Apply its migration manually before deploying this version or changing payment statuses; those changes are deliberately rejected if the audit table is missing. For future schema changes, take a verified backup and review an idempotent SQL migration script generated from the matching source revision:

```powershell
dotnet ef migrations script --idempotent --project backend\Accounting.BackOffice.Api.csproj --output .\migration.sql
```

Apply the reviewed script through an authorized, protected SQL administration path. Do not put production connection strings in the repository or run migrations from the deployment workflow. Verify the backup and application health after applying the script.

### User accounts

There is no public registration endpoint. All three accounts have the same application permissions. After applying the required Identity and audit migrations and deploying this version, an authorized operator can open an interactive shell in the running Container App and run:

```text
az containerapp exec --name promousas-accounting --resource-group rg-promousas-accounting --command /bin/sh
```

Then, in the interactive shell:

```text
dotnet /app/Accounting.BackOffice.Api.dll provision-user
```

Enter the account email and a password of at least 14 characters (including at least four distinct characters) twice at the hidden terminal prompts. Do not put passwords in command arguments, environment variables, chat, or logs. Run once for each account. Users sign in with their email and password; no authenticator app is required.

### Customer data and backups

Use the authenticated application UI to enter customer records; do not insert Identity users or customer records with hand-written SQL. The production app now refuses SQL connection strings that disable encryption or bypass server-certificate validation. Confirm automated backups have an appropriate retention period and perform and document a restore test before relying on those backups.

## CI/CD

- Pushes to `development` and pull requests targeting `main` or `development` build the Docker image without deploying it.
- Pushes to `main` build and publish the image to GitHub Container Registry, then deploy it to Azure Container Apps.
- The workflow uses GitHub Actions OIDC for Azure authentication. Configure the repository variables `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID` and a matching Azure federated credential for the `main` branch.
- Keep application configuration and credentials in the Azure Container App configuration or secret store, not in the repository.

The deployment workflow is in [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml).
