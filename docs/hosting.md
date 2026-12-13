# Optional cloud deployment for the assignment

Azure App Service can run the ASP.NET Core project on its built-in .NET runtime (Microsoft, 2025). The local demo only needs the .NET 10 SDK. A cloud demo additionally requires an Azure account and an App Service plan.

1. In Azure, create a Linux **Web App** with **Publish** set to **Code** and the runtime stack set to **.NET 10**. Use one instance for the SQLite demo.
2. Enable **HTTPS Only**. In the app's environment settings, set `Loans__DataPath` to `/home/serc-data` and `Loans__HttpsEdge` to `true`. Use this edge setting only with the private app listener behind Azure's HTTPS frontend. The data directory keeps SQLite and cookie protection keys outside the published site (Microsoft, 2026e).
3. Set `Loans__StaffUser` and `Loans__StaffPassword` in Azure's environment settings for the first deployment. Keep the password out of source control. Publish the project using the Visual Studio **Publish** option or the .NET deployment option in the Azure quickstart.
4. Open the site's HTTPS URL. Register a fictional borrower, sign in as staff in another browser profile, and approve a test request. Restart the Web App and confirm the account and loan still exist. Remove the two staff setup settings after provisioning.

Local HTTPS and restart checks were verified. Azure provisioning and its storage check are still pending. If you use the local demo in the presentation, describe Azure as the proposed host.
