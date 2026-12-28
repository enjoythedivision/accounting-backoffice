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

## CI/CD

- Pushes to `development` and pull requests targeting `main` or `development` build the Docker image without deploying it.
- Pushes to `main` build and publish the image to GitHub Container Registry, then deploy it to Azure Container Apps.
- The workflow uses GitHub Actions OIDC for Azure authentication. Configure the repository variables `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID` and a matching Azure federated credential for the `main` branch.
- Keep application configuration and credentials in the Azure Container App configuration or secret store, not in the repository.

The deployment workflow is in [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml).
