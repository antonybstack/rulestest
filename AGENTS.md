# Repository Guidelines

## Project Structure & Module Organization
The solution file `RulesEnginePoC.sln` links a .NET 9 minimal API in `RulesEngineDemo.Api` and an Angular 17 client in `frontend`. The API exposes an `/api/discount/evaluate` endpoint powered by the Microsoft RulesEngine workflow defined in `Rules/DiscountWorkflow.cs`. Models live under `Models/`, while orchestration helpers sit in `Services/`. The Angular app uses standalone components in `src/app/` with entry configuration in `src/main.ts`.

## Build, Test, and Development Commands
From the repo root run `dotnet restore` followed by `dotnet run --project RulesEngineDemo.Api` to start the backend. The Angular client is served by `npm install` then `npm start` inside `frontend/`, which launches `ng serve` on http://localhost:4200. Use `ng build` for a production bundle once dependencies are installed.

## Coding Style & Naming Conventions
Backend code follows nullable-enabled C# with file-scoped namespaces and expression-bodied members where they aid clarity. Prefer PascalCase for classes and public records, camelCase for locals, and keep rule identifiers descriptive (e.g., `VipHighValueOrder`). Frontend code follows Angular’s standalone component patterns with snake-case file names (such as `app.component.ts`) and strongly typed form models. Keep `apiBaseUrl` constants centralized for easy overrides.

## Testing Guidelines
Add unit coverage for rule orchestration by targeting the `DiscountEvaluator` service with `dotnet test` projects. When adding Angular features, prefer Jasmine/Karma or Jest specs colocated under `src/app/`. Strive for scenarios that cover each RulesEngine workflow branch and guard against regression in JSON contract shapes used by the client. Validate the end-to-end flow manually when adjusting CORS or API base URLs.

## Commit & Pull Request Guidelines
Write commits in the imperative mood (e.g., “Add loyalty discount workflow”) and keep related API and UI changes grouped when they rely on each other. Pull requests should include a short summary, testing notes (commands executed), and reference any tracking issue or user story. Include screenshots or screencasts when UI behavior changes so reviewers can verify the impact quickly.
