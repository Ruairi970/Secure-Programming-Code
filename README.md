# SERC College Equipment Loans

Visitors can browse equipment and register. Borrowers can request equipment and track their own requests. Staff approve or decline requests and record returns.

## Run locally

With the .NET 8 SDK installed, open a terminal in the repository folder and run:

```sh
dotnet run
```

The first run asks you to choose a password for the staff account. Enter it in the terminal and press Enter. The prompt shows asterisks as you type.

Open [https://localhost:7443](https://localhost:7443) to browse equipment. For staff access, choose **Sign in** and enter `demo-staff` as the username and the password you just chose. For a borrower account, use **Register**. Later runs reuse accounts and records from `data/`.

If the local HTTPS certificate is missing or untrusted, run `dotnet dev-certs https --trust` once and follow your system's prompts. Cloud staff setup is covered in the [hosting guide](docs/hosting.md).

## What to read for the demo

- `Pages/` contains HTML templates with small C# expressions. Files ending in `.cshtml.cs` handle the forms in C#.
- `LoanStore.cs` contains the database operations. The few SQL statements are inside C# and demonstrate parameter binding.
- `Program.cs` configures sign-in, cookies, and HTTPS. `LoanDatabase.cs` defines the one-active-loan rule.

## Checks and coursework

- [Requirements, design, and verification](docs/design.md)
- [15-minute slide outline and speaker notes](docs/presentation.md)
- [Cloud deployment on Azure App Service](docs/hosting.md)
- [Harvard references](docs/references.md)

For Moodle, use an archive of the committed source and your presentation prepared from the slide outline. Include the design and references. Keep credentials, keys and populated databases out of the submission.
