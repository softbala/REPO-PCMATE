PcMate — Full Angular + ASP.NET Core (Identity + Paytm + Docker) scaffold

This scaffold includes:
- server/: ASP.NET Core 7 Web API with Identity (SQLite), Paytm initiate/callback scaffold, Stripe & Razorpay endpoints, EF Core migrations, CSV upload.
- client/: Angular app scaffold (routing, services, admin UI).
- docker-compose.yml to run server and client and persist SQLite.

Important:
- The Paytm checksum implementation included is a best-effort port and needs to be tested/verified with Paytm sandbox credentials. For production use the official Paytm SDK or verify against Paytm test transactions.
- Replace secrets in server/appsettings.json or set environment variables before running in production.

See server/README.md and client/README.md for local run steps.
