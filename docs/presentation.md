# 15-minute slide outline and speaker notes

## 0–2 minutes · Purpose and requirements

**Slide:** SERC equipment loans. Visitors browse, borrowers request, and staff approve and record returns.

**Say:** A borrower needs to know what is available. Staff need a record of approvals and returns. The main database rule is one active loan per item. The prototype assumes public self-registration and staff decisions.

## 2–4 minutes · Design and platform

**Slide:** Browser → HTTPS → Razor Pages and Identity → SQLite. Show the design diagram.

**Say:** C# builds on the original console app. Razor Pages keeps form and handler together. Identity supplies accounts and password hashing (Microsoft, 2026b). SQLite fits a single app instance. Render supports the HTTPS service and persistent disk in the deployment plan (Render, n.d.b; Render, n.d.c). Name the environment you are actually demonstrating.

## 4–10 minutes · Follow one request from borrower to staff

**Slide:** One loan request, several protections. Cite OWASP Foundation (n.d.), Microsoft (2022) and Microsoft (2026c; 2026d).

| Time | What to do and expect | Code and explanation |
| --- | --- | --- |
| 4:00–5:30 | In the borrower profile, open `/Staff`. Expect **Access denied**. Return to **My requests**. | Open `Pages/Staff.cshtml.cs` at the Staff role attribute. Explain why reaching the URL cannot grant permission. |
| 5:30–7:00 | Request **Digital camera**. Enter `Jamie O'Neill` and note `<b>Jamie</b>`. Choose **Send request**. Switch to the staff profile and refresh **Staff**. | Open `LoanStore.cs` at `Submit`. Show why the interpolated SQL API sends the name, note, and ID as parameters. Point out the preserved apostrophe. |
| 7:00–8:30 | On the pending request, point to the literal `<b>Jamie</b>` text. | Open `Pages/Staff.cshtml` at `@request.Note`. Explain how encoding keeps stored text from becoming markup. |
| 8:30–10:00 | Use developer tools in the staff browser to show the Secure, HttpOnly and SameSite cookie attributes. Hide the Value column or use a cropped screenshot. | Open `Program.cs` at `ConfigureApplicationCookie`. Explain the flags, the 20-minute lifetime and the limits of sign-out. Finish the main walkthrough here. |

## 10–12 minutes · Database and supporting checks

**Slide:** One active loan per item. Cite SQLite (n.d.), Microsoft (2026a) and OWASP Foundation (n.d.).

Have the second borrower submit another request for **Digital camera** before presenting. Approve Jamie's request in **Staff** and then try to approve the second. Expect **This item already has an active loan. The request is still pending.** Record the first return and approve the second. Point to the filtered index in `LoanDatabase.cs` and the transaction in `LoanStore.Approve`.

Show the recorded automated results for cross-account ownership (404), missing antiforgery token (400), and an unknown equipment ID (no new row). Explain what each result confirms.

## 12–15 minutes · Future work, self-evaluation and wrap-up

**Slide:** Next steps and reflection. Pick two improvements, such as college single sign-on and server-side session revocation. Explain how each relates to the requirements. Leave time for a question.

Write your own answers before presenting:

- What did you learn moving a C# console project to the web?
- Which design choice can you explain most clearly, and what supports it?
- What was difficult to verify, and how did you check it?
- What would you improve first?

## Rehearsal and fallback

- Keep separate browser profiles signed in as borrower and staff. Start at **My requests** in the borrower profile.
- Check that the camera is available and only the second borrower's camera request is pending. Rehearse in a separate database.
- Open the source files in advance. Keep passwords and cookie values off screen.
- If cloud hosting is unavailable, run the same flow over local HTTPS. Keep the automated test results ready.
- Use [the Harvard references](references.md) for your reference slide. Submit your completed presentation and committed source archive to Moodle.
