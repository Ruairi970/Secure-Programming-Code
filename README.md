# SERC College Equipment Loans

Visitors can browse equipment and register. Borrowers can request equipment and track their own requests. Staff approve or decline requests and record returns.

## Run locally

Install the .NET 8 SDK and trust the ASP.NET Core development certificate:

```sh
dotnet dev-certs https --trust
```

From the repository folder, create the first staff account with a password of at least 12 characters, including upper and lower case letters, a digit, and a symbol. In Bash:

```sh
export Loans__StaffUser=demo-staff
read -rsp 'New staff password: ' Loans__StaffPassword; printf '\n'
export Loans__StaffPassword
dotnet run --urls https://localhost:7443
```

In PowerShell 7, use `$env:Loans__StaffUser = 'demo-staff'` and `$env:Loans__StaffPassword = Read-Host 'New staff password' -MaskInput`, then run the same `dotnet run` command.

Open **https://localhost:7443**. Register two fictional borrowers using the registration page. Sign in as staff in a separate browser profile. Remove the staff setup variables after the first successful start. The account, database and cookie protection keys persist in the private `data/` directory. The earlier console project uses a separate database and is available in Git history.

## Checks and coursework

- Run `bash checks/run-local.sh` with .NET 8, Python 3, OpenSSL, and curl. It uses HTTPS and a fresh, disposable database.
- [Requirements, design, and verification](docs/design.md)
- [15-minute slide outline and speaker notes](docs/presentation.md)
- [Cloud deployment on Render](docs/hosting.md)
- [Harvard references](docs/references.md)

For Moodle, use an archive of the committed source and your presentation prepared from the slide outline. Include the design and references. Keep credentials, keys and populated databases out of the submission.
