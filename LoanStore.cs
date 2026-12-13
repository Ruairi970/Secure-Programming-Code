using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public sealed class LoanStore(LoanDatabase database)
{
    public Task<List<Equipment>> Available()
    {
        return database.Equipment.AsNoTracking()
            .Where(item => !database.Loans.Any(loan => loan.EquipmentId == item.Id && loan.ReturnedAt == null))
            .OrderBy(item => item.Id).ToListAsync();
    }

    public IQueryable<LoanRequest> RequestsFor(string strBorrowerId)
    {
        return database.Requests.AsNoTracking().Include(request => request.Equipment)
            .Include(request => request.Borrower).Include(request => request.Loan).Where(request => request.BorrowerId == strBorrowerId);
    }

    public Task<int> Submit(int iEquipmentId, string strBorrowerId, string strNote)
    {
        // Keep the original BorrowerName column populated for existing databases.
        // The staff pages read the account name through BorrowerId.
        // EF sends interpolated values as SQL parameters.
        return database.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "Requests" ("EquipmentId", "BorrowerId", "BorrowerName", "Note", "Status")
            SELECT equipment."Id", borrower."Id", borrower."UserName", {strNote}, 'Pending'
            FROM "Equipment" AS equipment
            JOIN "AspNetUsers" AS borrower ON borrower."Id" = {strBorrowerId}
            WHERE equipment."Id" = {iEquipmentId}
              AND NOT EXISTS (
                SELECT 1 FROM "Loans" WHERE "EquipmentId" = {iEquipmentId} AND "ReturnedAt" IS NULL
              )
            """);
    }

    public Task<List<LoanRequest>> Pending()
    {
        return database.Requests.AsNoTracking().Include(request => request.Equipment)
            .Include(request => request.Borrower).Where(request => request.Status == "Pending").OrderBy(request => request.Id).ToListAsync();
    }

    public Task<List<Loan>> Active()
    {
        return database.Loans.AsNoTracking().Include(loan => loan.Equipment).Include(loan => loan.Request).ThenInclude(request => request.Borrower)
            .Where(loan => loan.ReturnedAt == null).OrderBy(loan => loan.Id).ToListAsync();
    }

    public async Task<string> Approve(int iRequestId)
    {
        using var transaction = await database.Database.BeginTransactionAsync();
        int iChanged = await database.Requests.Where(request => request.Id == iRequestId && request.Status == "Pending")
            .ExecuteUpdateAsync(update => update.SetProperty(request => request.Status, "Approved"));

        if (iChanged == 0)
            return "That request is no longer pending.";

        try
        {
            await database.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "Loans" ("RequestId", "EquipmentId")
                SELECT "Id", "EquipmentId" FROM "Requests" WHERE "Id" = {iRequestId}
                """);
            await transaction.CommitAsync();
            return "Request approved.";
        }
        catch (SqliteException error) when (error.SqliteExtendedErrorCode == 2067)
        {
            await transaction.RollbackAsync();
            return "This item already has an active loan. The request is still pending.";
        }
    }

    public async Task<string> Decline(int iRequestId)
    {
        int iChanged = await database.Requests.Where(request => request.Id == iRequestId && request.Status == "Pending")
            .ExecuteUpdateAsync(update => update.SetProperty(request => request.Status, "Declined"));
        return iChanged == 1 ? "Request declined." : "That request is no longer pending.";
    }

    public async Task<string> Return(int iLoanId)
    {
        DateTime returnedAt = DateTime.UtcNow;
        int iChanged = await database.Loans.Where(loan => loan.Id == iLoanId && loan.ReturnedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(loan => loan.ReturnedAt, returnedAt));
        return iChanged == 1 ? "Equipment returned." : "That loan is no longer active.";
    }
}
