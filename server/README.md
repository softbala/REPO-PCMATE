Server (ASP.NET Core) setup:

1. Install .NET 7 SDK.
2. From server/ run:
   dotnet restore
   dotnet build
   dotnet ef migrations add InitialCreate   # optional, requires dotnet-ef tool
   dotnet run

3. The app will create SQLite DB pcmate.db in the working directory.
4. Admin seeded: username from appsettings Admin:User (default 'admin') and password Admin:Pass (default 'Password123!').

Paytm:
- This project includes a simplified checksum generator (server/Utils/PaytmChecksum.cs). Paytm's official checksum algorithm is different; validate in Paytm sandbox and replace with official SDK if needed.
- initiate endpoint calls Paytm's staging initiateTransaction URL; ensure Paytm:Mid and Paytm:MerchantKey are set.
