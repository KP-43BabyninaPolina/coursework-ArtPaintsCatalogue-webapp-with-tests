# ArtPaintsCatalogue

A web application for cataloguing fine-art paints, accompanied by API and UI test projects.

## Requirements

- .NET SDK 10.0
- Node.js `^20.19.0` or `>=22.12.0`, with npm
- SQLite is used through Entity Framework Core; no separate database server is required.

## Run locally

1. In `paint-catalogue-client`, copy `.env.example` to `.env` and set the API URL:

   ```env
   VITE_API_URL=http://localhost:5144
   ```

2. From the repository root, restore the local EF tool, create the SQLite database by applying its migrations, and start the server:

   ```sh
   dotnet tool restore
   dotnet ef database update --project PaintCatalogue-WebAPI --startup-project PaintCatalogue-WebAPI
   dotnet run --project PaintCatalogue-WebAPI
   ```

   `dotnet ef database update` creates the database if it does not exist and applies pending migrations.The API unit tests use mocks and do not require a database. The UI tests require the API and an initialized database schema, but create and clean up their own records, so the seeded rows are not required.

3. In a separate terminal, install client dependencies and start the UI:

   ```sh
   cd paint-catalogue-client
   npm ci
   npm run dev
   ```

## Addresses

- API: `http://localhost:5144`
- UI: `http://localhost:5173`