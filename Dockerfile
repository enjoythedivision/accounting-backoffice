# Stage 1 - Frontend
FROM node:22-alpine AS frontend
WORKDIR /app

COPY frontend/package*.json ./
RUN npm ci

COPY frontend/ ./
RUN npm run build


# Stage 2 - Backend
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /app

COPY backend/*.csproj ./
RUN dotnet restore

COPY backend/ ./
RUN dotnet publish -c Release -o /app/publish --no-restore


# Stage 3 - Final
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=backend /app/publish ./
COPY --from=frontend /app/dist ./wwwroot

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "Accounting.BackOffice.Api.dll"]