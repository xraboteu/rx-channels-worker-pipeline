# Employee Events Pipeline

Solution .NET 8 démontrant un pipeline asynchrone avec ASP.NET Core Minimal API, System.Threading.Channels, BackgroundService et Rx.NET.

## Exécution

```bash
cd src/Api
dotnet run
```

L'API écoute sur `http://localhost:5000`.

## Test avec curl

```bash
curl -X POST http://localhost:5000/employees/events \
  -H "Content-Type: application/json" \
  -d "{\"employeeId\": \"3fa85f64-5717-4562-b3fc-2c963f66afa6\", \"eventType\": \"Created\", \"occurredAt\": \"2025-03-17T10:00:00Z\"}"
```

Sur Windows (PowerShell) :

```powershell
Invoke-RestMethod -Uri "http://localhost:5000/employees/events" -Method POST -ContentType "application/json" -Body '{"employeeId":"3fa85f64-5717-4562-b3fc-2c963f66afa6","eventType":"Created","occurredAt":"2025-03-17T10:00:00Z"}'
```
