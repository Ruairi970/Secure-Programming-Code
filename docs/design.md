# Design and security evidence

A public equipment list helps borrowers see what they can request. Staff need a record of approvals and returns to avoid lending the same item twice. Assumptions for this prototype are fictional users and data, public self-registration, a single app instance, and multiple pending requests allowed before an item goes on loan.

| Requirement | Implementation |
| --- | --- |
| Visitors can see equipment availability | The public page shows equipment names, with no borrower or request details. |
| Borrowers can request equipment and check status | Registration assigns Borrower. Request reads filter by the authenticated account ID. |
| Staff can decide requests and record returns | A protected Razor Page requires the Staff role. The operator provisions the first staff account. |
| One active loan per item | A transaction combines the approval and loan insert. SQLite enforces a partial unique index. |
| Records survive restarts | SQLite and cookie protection keys live in a private data directory mounted on persistent storage. |

```text
Visitor / borrower / staff browser
          | HTTPS
          v
Azure HTTPS edge -> ASP.NET Core Razor Pages
                  | Identity: sign-in, roles, cookies
                  | LoanStore: requests and returns
                  v
               SQLite on a persistent disk
```

C# and SQLite build on the original console project. Razor Pages keeps forms beside their handlers and encodes text on output (Microsoft, 2026c). Identity supplies password hashing and accounts (Microsoft, 2026b). EF Core binds values in the interpolated SQL API (Microsoft, 2022). SQLite's index applies only to rows without a return timestamp (SQLite, n.d.). Azure App Service can run the published .NET app directly and provides persistent app storage (Microsoft, 2025; Microsoft, 2026e).

## Risks and verified controls

The risks below were considered during design. Results are from automated checks of the implemented app over local HTTPS.

| Risk and potential impact | OWASP checklist section (OWASP Foundation, n.d.) | Implementation | Actual result |
| --- | --- | --- | --- |
| SQL input could alter a query and expose or change records. | Database security | `LoanStore.Submit` and `Approve` pass bound values. Other data operations use EF-generated SQL. | Passed. A straight apostrophe in a request note survived storage and display. |
| A stored note could become markup in the staff browser. | Output encoding | `Pages/Staff.cshtml` uses Razor encoding at `@request.Note`. A same-origin content security policy is an additional layer. | Passed. The HTTP response encoded both tags in the harmless note. |
| An exposed session could let another person act as that account. | Session management and communication security | `Program.cs` configures HTTPS, Secure, HttpOnly, SameSite=Lax and a non-sliding 20-minute ticket. | Passed. The sign-in response issued the flags. Signing out removed access in that client. |
| Borrowers could see private records or take staff actions. | Access control | `RequestsModel.OnGetAsync`, `LoanStore.RequestsFor`, and the Staff role on `StaffModel`. | Passed. The other borrower's detail returned 404. A borrower's staff POST was denied and created no loan. |
| A forged form could change records in a signed-in browser. | Session management and access control | Razor Pages antiforgery and POST forms (Microsoft, 2026a). | Passed. A signed-in request missing its token returned 400 and wrote nothing. |
| Weak password handling could increase unauthorised access. | Authentication and password management, data protection | Identity hashing, password rules, generic login failures, a five-attempt lockout and an IP rate limit on account pages. | Passed. Five failures caused a temporary lockout. Setup credentials are supplied externally. |
| Invalid input or concurrent approvals could create bad records. | Input validation and database security | Request handler validation, `LoanStore.Approve` transaction, and `LoanDatabase.OnModelCreating` index. | Passed. An overlong note and an invalid equipment ID wrote nothing. Duplicate approval left the request pending. Concurrent approvals left one loan and one pending request. Recording a return allowed another approval. |
| Errors could expose internal details or records could disappear on restart. | Error handling and logging, data protection | Production exception page and a private data directory. | Accounts and loans survived a local process restart. Verify App Service storage after provisioning as described in the hosting guide. |

HTTPS protects cookies in transit. Secure limits transport to HTTPS, HttpOnly limits script access, and SameSite limits when browsers attach the cookie to cross-site requests (Microsoft, 2026d). Sign-out clears the current browser's cookie. An already copied valid cookie can remain usable until expiry unless the server invalidates it. The short lifetime limits that window.

Future work includes SERC single sign-on, staff MFA, central session revocation, managed key storage, audit history, and backups. Requests use the authenticated account ID and display its username. Self-registration does not verify a person’s real-world identity. Before real use, verify borrower identity, define privacy and retention rules, and adopt database migrations for schema changes.
