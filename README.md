# SERC College Equipment Loan System

A prototype for browsing equipment, requesting loans, and recording approvals and returns.

## Run locally
Install the .NET 10 SDK and run these commands from the project folder.

```sh
dotnet dev-certs https --trust
```

```sh
dotnet run
```

On the first run, choose a password for `demo-staff` in the terminal. Open [https://localhost:7443](https://localhost:7443) and choose **Sign in** to use that account, or **Register** to create a borrower account. The app stores local data in `data/`.

## Documentation

- [Design and security checks](docs/design.md)
- [Azure deployment](docs/hosting.md)
- [References](docs/references.md)
