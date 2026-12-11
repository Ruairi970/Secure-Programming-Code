# SERC College Equipment Loans

A C# console app for recording equipment loans with fictional student names.

## Run the app

Install the .NET 8 SDK. Open a terminal in the project folder and run:

```sh
dotnet run
```

The app creates `equipment.db` in the current folder and adds three items. Loans persist between runs. For a clean rehearsal, close the app, rename `equipment.db` if it exists, and run the app again.

## 15-minute demo

| Time | What to do on screen | Code to open and explain |
| --- | --- | --- |
| 0–2 min | Run the app, choose **1**, and point out the camera, tripod, and laptop. | In `Program.cs`, open `Menu`. The menu directs staff to each operation and SQLite keeps the records between runs. |
| 2–6 min | Choose **2**, enter ID `1` and the fictional name `Jamie O'Neill` using a straight apostrophe. Choose **3** and read the stored name from the active loans list. | Open `RecordLoan`. Show the fixed SQL with `$studentName` and `$equipmentId`, then show where the two values are bound. When input is pasted into SQL text, a quote can change how SQLite reads the statement and create an injection risk. A bound value is handled separately as data, so the apostrophe stays part of the name. |
| 6–9 min | Choose **2** and type `abc` as the equipment ID. Try again with ID `2` and press Enter at the name prompt. Choose **1** to see that the tripod is still available. | Open `ReadEquipmentId` and the start of `RecordLoan`. The code that writes to the database checks for a positive whole number and a nonempty name after trimming spaces. The insert selects an existing equipment ID. The database supplies the return timestamp. |
| 9–12 min | Choose **2** and try to loan ID `1` to `Alex Morgan`. Show the duplicate warning. Choose **4**, enter `1`, then use **1** to show the camera is available again. Use **2** to loan it to Alex and **3** to confirm. | Open `SetUpDatabase`, `RecordLoan`, and `ReturnEquipment`. The unique index applies only to rows with a missing return timestamp. SQLite rejects the second active loan, even if both attempts reach the database. Recording a return keeps the old row and frees up the equipment. |
| 12–15 min | Ask which check keeps a quote in a name, which rejects `abc`, and which stops two active loans. Leave time for questions. | The answers are parameter binding, application-side validation, and the database's unique index. |
