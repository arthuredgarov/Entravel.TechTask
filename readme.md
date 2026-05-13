# Order Processing Service

## Overview

A minimal asynchronous order processing microservice built with:

- .NET 10
- ASP.NET Core Minimal APIs
- PostgreSQL
- RabbitMQ
- Docker

The service accepts orders immediately and processes them asynchronously through a background worker.

---

## Running the Service

### Start containers

docker compose up --build

### Swagger

http://localhost:8080/swagger

### RabbitMQ Management UI

http://localhost:15672

Credentials:

guest / guest

---

## Example Request

POST /api/orders

{
  "customerId": "customer-001",
  "totalAmount": 2500,
  "items": [
    {
      "productSku": "LAPTOP-001",
      "quantity": 1,
      "unitPrice": 2500
    }
  ]
}

---

## Observability

The service logs processed orders and exposes a simple metrics endpoint:

GET /metrics

---

## Assumptions

- Inventory is pre-seeded at startup.
- Single worker instance.
- Eventual consistency is acceptable.
- Order processing is simulated.
- Orders are processed at least once.