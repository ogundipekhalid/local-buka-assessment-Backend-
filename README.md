# LocalBuka Backend

ASP.NET Core 10 API with EF Core/SQLite, authentication, restaurant discovery, and reviews.

## Run locally

Prerequisite: the **.NET 10 SDK**. Run the following from the backend repository root. The API uses **SQLite**, a free local database that needs no separate database server. By default, SQLite creates `localbuka.db` in the API project directory.

```powershell
dotnet restore
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:Key" $key --project src/LocalBuka.API/LocalBuka.API.csproj
$rng.Dispose()
Remove-Variable bytes, key, rng
dotnet run --project src/LocalBuka.API/LocalBuka.API.csproj
```

The generated signing key is stored in .NET User Secrets outside the repository. Never commit real JWT keys, passwords, or local development settings; `appsettings.Development.json` is ignored by Git. For deployment, provide the key through the hosting provider's secret environment configuration (`Jwt__Key`).

On startup, the API applies EF migrations and seeds 50 sample restaurants if the database is empty. The local launch profile uses `http://localhost:49325` and `https://localhost:49324`. Swagger UI is available at `/swagger` in Development.

## Deploy to Render (Docker)

The repository includes a Dockerfile at its root. In Render, create a **Web Service**, connect this repository, choose **Docker**, leave the Root Directory blank, and use the repository's root `Dockerfile`.

Set these Render environment variables:

| Key | Value |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Jwt__Key` | A new randomly generated secret with at least 32 characters |
| `Swagger__Enabled` | `true` to expose Swagger UI at `/swagger` |
| `Cors__AllowedOrigins__0` | The deployed frontend origin, for example `https://your-app.example` |

Do not commit the JWT key or share it publicly. The Docker image binds to port `10000` and defaults to SQLite at `/tmp/localbuka.db`.

**Free-tier database limitation:** Render's free service filesystem is ephemeral. The SQLite database, user accounts, and reviews can be erased when the service restarts or is redeployed. The API migrates and reseeds the sample restaurants on each fresh startup, but user and review data will not persist. For durable production data, use a managed PostgreSQL database and configure a persistent connection string; the current API is configured for SQLite.

The API applies migrations and seeds the sample restaurants at startup in every environment. Deploy one API instance when using SQLite so concurrent startup migrations do not contend.

After deployment, verify `https://YOUR-SERVICE.onrender.com/health`, then try Swagger if enabled. For Expo web, configure `EXPO_PUBLIC_API_URL` to the backend base URL and set `Cors__AllowedOrigins__0` to the exact frontend origin (scheme and hostname, no trailing slash). Native mobile clients do not use browser CORS.

## API examples

### Search and filter

```bash
curl "http://localhost:49325/api/restaurants?search=jollof&cuisine=Jollof&cuisine=Nigerian&priceTier=2&minRating=4&dietary=Halal&openNow=true&sort=Rating&page=1&pageSize=10"
```

The list endpoint supports repeated `cuisine` values and sorting by `Rating`, `DeliveryTime`, or `Price`. It returns page metadata and `hasMore`.

### Restaurant details

```bash
curl http://localhost:49325/api/restaurants/RESTAURANT_GUID
```

### Register and log in

```bash
curl -X POST http://localhost:49325/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"fullName":"Ada Test","email":"ada@example.com","password":"Password123!"}'
```

Login at `POST /api/auth/login` with email and password. The response includes a bearer token.

### Submit an authenticated review

```bash
curl -X POST http://localhost:49325/api/restaurants/RESTAURANT_GUID/reviews \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"rating":5,"comment":"Excellent jollof and fast delivery."}'
```

## Tests

```powershell
dotnet test tests/LocalBuka.UnitTests/LocalBuka.UnitTests.csproj
dotnet test tests/LocalBuka.IntegrationTests/LocalBuka.IntegrationTests.csproj
```
