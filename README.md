# Rules Engine PoC

This proof of concept pairs a .NET 9 minimal API and an Angular 17 client to demonstrate how Microsoft RulesEngine can deliver dynamic discount recommendations.

## Prerequisites
- .NET 9 SDK (or latest LTS)
- Node.js 18+ and npm

## Getting Started
1. Restore and run the API:
   ```bash
   dotnet restore
   dotnet run --project RulesEngineDemo.Api
   ```
   The API listens on `http://localhost:5184` by default.
2. Install and launch the Angular client:
   ```bash
   cd frontend
   npm install
   npm start
   ```
   Open the app at http://localhost:4200 and submit the form to evaluate rules.

Update the `apiBaseUrl` constant in `frontend/src/app/app.component.ts` if the backend runs on a different origin.

## Folder Overview
- `RulesEngineDemo.Api` – Minimal API hosting the `order-discount` workflow powered by Microsoft RulesEngine.
- `frontend` – Angular client with a reactive form that posts evaluation requests and renders matched rules.

## Next Steps
- Extend `DiscountWorkflow` with more business rules and actions.
- Persist workflows externally (JSON, storage) for runtime updates.
- Add automated tests for both API logic and UI flows.
