# Agent Session Control Plane

ASP.NET Core 8 + Angular 19 control plane inspired by computer-use session managers.

Integrations (free by default):
- **Workday** — operator provisioning from mock HR directory
- **Azure AI** — local agent replies / planning adapter
- **Payments** — mock/Stripe test session checkout ($40)

```bash
dotnet run --project src/SessionPlane.Api --urls http://127.0.0.1:5094
cd web && npm install && npm start -- --port 4207
```

## Authorship

Maintained by Finn6667.

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
