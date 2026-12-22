import { existsSync } from "node:fs";
import { loadEnvFile } from "node:process";
import { spawn } from "node:child_process";
import { fileURLToPath } from "node:url";

const root = fileURLToPath(new URL("../", import.meta.url));

// Match the CLI's choice of env file. Existing process variables take priority.
for (const name of [".env", ".env.local"]) {
  const path = fileURLToPath(new URL(`../${name}`, import.meta.url));
  if (existsSync(path)) {
    loadEnvFile(path);
    break;
  }
}

if (!process.env.DATABASE_URL?.trim()) {
  console.error("DATABASE_URL is required. Complete Neon sign-in and run npx neon@latest deploy.");
  process.exit(1);
}

const updateDatabase = process.argv[2] === "--db-update";
const childEnv = {
  ...process.env,
  ASPNETCORE_ENVIRONMENT: process.env.ASPNETCORE_ENVIRONMENT || process.env.DOTNET_ENVIRONMENT || "Development",
  ASPNETCORE_URLS: process.env.ASPNETCORE_URLS || "http://localhost:5080",
};

if (updateDatabase) {
  // Use the same database through its direct endpoint for EF's migration lock.
  let appUrl, directUrl;
  try {
    appUrl = new URL(process.env.DATABASE_URL);
    directUrl = new URL(process.env.DATABASE_URL_UNPOOLED || process.env.DATABASE_URL);
  } catch {
    console.error("Migration database URLs must be valid PostgreSQL URLs.");
    process.exit(1);
  }
  if (directUrl.hostname.includes("-pooler.")
      || directUrl.hostname !== appUrl.hostname.replace("-pooler.", ".")
      || directUrl.port !== appUrl.port || directUrl.pathname !== appUrl.pathname) {
    console.error("Migrations require a direct DATABASE_URL_UNPOOLED for the same application database.");
    process.exit(1);
  }
  childEnv.DATABASE_URL = directUrl.href;
}

const dotnetArgs = updateDatabase ? [
  "ef", "database", "update", "--project", "backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj",
  "--configuration", "Release", "--", "--environment", "Development",
] : [
  "run", "--project", "backend/Accounting.BackOffice.Api/Accounting.BackOffice.Api.csproj",
  "--configuration", "Release", "--no-launch-profile",
  "--", ...process.argv.slice(2),
];

const child = spawn("dotnet", dotnetArgs, {
  cwd: root,
  stdio: "inherit",
  env: childEnv,
});

for (const signal of ["SIGINT", "SIGTERM"]) {
  process.on(signal, () => child.kill(signal));
}

child.on("error", () => {
  console.error("Could not start dotnet. Check that the .NET 10 SDK is installed.");
  process.exitCode = 1;
});
child.on("exit", (code, signal) => {
  process.exitCode = code ?? (signal ? 1 : 0);
});
