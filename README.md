# ACMEPAY - ASP.NET Core Payment Processing API (Sample)

## Overview
This project implements a simple payment processing API for the ACMEPAY assessment.

Implemented endpoints:
- `POST /api/v1/payments/authorize` - create an authorization (returns 201).
- `GET /api/v1/payments` - list transactions with pagination.
- `GET /api/v1/payments/{id}` - get single transaction by GUID.
- `POST /api/v1/payments/{id}/capture` - capture an AUTHORIZED transaction.
- `POST /api/v1/payments/{id}/void` - void an AUTHORIZED transaction.

## Requirements
- .NET 8 SDK

## Run locally
1. Clone to your local machine
2. Restore packages:
   ```
   dotnet restore ACMEPAY.API.csproj  
   ```
3. Run the API:
   ```
   dotnet run --project ACMEPAY.API.csproj 
   ```

   should you need to change port use this
   ```
   dotnet run --project ACMEPAY.API.csproj --urls "http://localhost:{port}"
   ```
   The app will create `acmepay.db` SQLite file automatically.
   
4. Open Swagger UI:
   ```
   https://localhost:5000/swagger
   ```
   (port may vary)

## Notes
- CVV is validated but NOT stored.
- Card numbers are masked before saving (first 6, last 4 visible).
- Transaction IDs are GUIDs.
- Database is SQLite by default (see `appsettings.json`).

# Example cURL requests

## Authorize
curl -X POST http://localhost:5000/api/v1/payments/authorize \
  -H 'Content-Type: application/json' \
  -d '{
    "amount": 100.50,
    "currency": "USD",
    "cardNumber": "4111111111111111",
    "cardHolderName": "John Doe",
    "expirationMonth": 12,
    "expirationYear": 2025,
    "cvv": "123",
    "orderReference": "ORDER-12345"
}'

## List
curl http://localhost:5000/api/v1/payments
