# SERC College Equipment Loans

Visitors can browse equipment and register. Borrowers can request equipment and track their own requests. Staff approve or decline requests and record returns.

## Run locally

With the .NET 8 SDK installed, open a terminal in the repository folder and run:

```sh
dotnet run
```

On the first run, type a password in the terminal for the `demo-staff` account and press Enter. The prompt shows asterisks as you type. Open [https://localhost:7443](https://localhost:7443) and sign in as `demo-staff`, or use **Register** to create a fictional borrower. Later runs use the existing accounts and loan records in `data/`.

If the local HTTPS certificate is missing or untrusted, run `dotnet dev-certs https --trust` once and follow your system's prompts. Cloud staff setup is covered in the [hosting guide](docs/hosting.md).

## Checks and coursework

- Run `bash checks/run-local.sh` with .NET 8, Python 3, OpenSSL, and curl. It uses HTTPS and a fresh, disposable database.
- [Requirements, design, and verification](docs/design.md)
- [15-minute slide outline and speaker notes](docs/presentation.md)
- [Cloud deployment on Render](docs/hosting.md)
- [Harvard references](docs/references.md)

For Moodle, use an archive of the committed source and your presentation prepared from the slide outline. Include the design and references. Keep credentials, keys and populated databases out of the submission.
