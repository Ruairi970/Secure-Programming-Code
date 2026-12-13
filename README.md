# SERC College Equipment Loans

A prototype for browsing equipment, requesting loans, and recording approvals and returns.

## Run locally

Install the .NET 8 SDK and run this command from the project folder:

```sh
dotnet run
```

On the first run, choose a password for `demo-staff` in the terminal. Open [https://localhost:7443](https://localhost:7443) and choose **Sign in** to use that account, or **Register** to create a borrower account. The app stores local data in `data/`.

If your browser does not trust the development certificate, run `dotnet dev-certs https --trust`.

## Documentation

- [Design and security checks](docs/design.md)
- [Azure deployment](docs/hosting.md)
- [References](docs/references.md)
