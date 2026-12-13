using System.Text;
using Microsoft.AspNetCore.Identity;

internal static class AccountSetup
{
    internal static async Task Initialise(IServiceProvider services, IConfiguration config, bool bLocalSetup)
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
        UserManager<IdentityUser> users = services.GetRequiredService<UserManager<IdentityUser>>();
        if (strUser == null && strPassword == null)
        {
            if (!bLocalSetup || Console.IsInputRedirected || (await users.GetUsersInRoleAsync("Staff")).Count > 0)
                return;

            strUser = "demo-staff";
            if (await users.FindByNameAsync(strUser) != null)
                throw new InvalidOperationException("Choose a different staff username using the hosting setup instructions.");

            Console.WriteLine($"First-time staff setup. Your website username is {strUser}.");
            Console.WriteLine("Choose a password now, then use it on the website sign-in page.");
            Console.WriteLine("Use at least 12 characters with upper and lower case letters, a number and a symbol.");
            strPassword = ReadPassword();
        }

        if (string.IsNullOrWhiteSpace(strUser) || string.IsNullOrEmpty(strPassword))
            throw new InvalidOperationException("Supply both staff setup settings.");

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

    private static string ReadPassword()
    {
        Console.Write("New staff password (shown as *): ");
        StringBuilder password = new();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar) && password.Length < 128)
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Account setup failed: " +
                string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}
