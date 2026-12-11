using Microsoft.AspNetCore.Identity;

internal static class AccountSetup
{
    internal static async Task Initialise(IServiceProvider services, IConfiguration config)
    {
        LoanDatabase database = services.GetRequiredService<LoanDatabase>();
        await database.Database.EnsureCreatedAsync();

        RoleManager<IdentityRole> roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (string strRole in new[] { "Borrower", "Staff" })
        {
            if (!await roles.RoleExistsAsync(strRole))
                Check(await roles.CreateAsync(new IdentityRole(strRole)));
        }

        string? strUser = config["Loans:StaffUser"];
        string? strPassword = config["Loans:StaffPassword"];
        if (strUser == null && strPassword == null)
            return;

        if (string.IsNullOrWhiteSpace(strUser) || string.IsNullOrEmpty(strPassword))
            throw new InvalidOperationException("Supply both staff setup settings.");

        UserManager<IdentityUser> users = services.GetRequiredService<UserManager<IdentityUser>>();
        IdentityUser? existing = await users.FindByNameAsync(strUser);
        if (existing != null)
        {
            if (!await users.IsInRoleAsync(existing, "Staff"))
                throw new InvalidOperationException("The staff setup username belongs to an existing borrower.");
            return;
        }

        using var transaction = await database.Database.BeginTransactionAsync();
        IdentityUser user = new() { UserName = strUser };
        Check(await users.CreateAsync(user, strPassword));
        Check(await users.AddToRoleAsync(user, "Staff"));
        await transaction.CommitAsync();
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Account setup failed: " +
                string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}
