# Deploy on Render

Render supports Docker web services, HTTPS at its edge, and a persistent disk attached to one service instance (Render, n.d.a; Render, n.d.b; Render, n.d.c). The persistent disk requires an eligible paid service.

1. Create a **Web Service** in Render from the GitHub repository. Select the branch containing the web app and choose **Docker**. The container listens on port `8080`.
2. Attach a persistent disk at `/var/lib/serc` before the first deployment. It stores SQLite and the cookie protection keys. The container prepares that directory and drops to the `app` user.
3. Set the service environment variables `Loans__StaffUser`, `Loans__StaffPassword`, and `Loans__HttpsEdge=true`. This last setting is only for a private HTTP listener behind a verified HTTPS-only edge. Keep the backend private and use the Render HTTPS URL.
4. Deploy. Register a fictional borrower and sign in as staff in a separate browser profile. In browser developer tools inspect the authentication cookie attributes with its value hidden.
5. Request and approve a fictional loan, then restart the service in Render. Check that you can still sign in and the active loan is visible. Remove the two staff setup variables after successful provisioning.
6. Keep one instance. Scaling would require a shared database and key store. Restrict disk access and add backups before handling real data.

The local HTTPS test verified persistence across an app restart. Provisioning a Render service and disk requires access to a Render account. Repeat the HTTPS and persistence checks after deployment.
