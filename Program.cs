using System;
using Microsoft.Data.Sqlite;

namespace SERCEquipmentLoans
{
    internal class Program
    {
        static void Main()
        {
            using SqliteConnection connection = new SqliteConnection("Data Source=equipment.db;Foreign Keys=True");
            connection.Open();
            SetUpDatabase(connection);

            Menu(connection);
        }

        static void Menu(SqliteConnection connection)
        {
            int iMenu = 0;
            do
            {
                Console.WriteLine();
                Console.WriteLine("SERC College Equipment Loans");
                Console.WriteLine("".PadRight(28, '-'));
                Console.WriteLine("1. View available equipment");
                Console.WriteLine("2. Record a loan");
                Console.WriteLine("3. View active loans");
                Console.WriteLine("4. Return equipment");
                Console.WriteLine("9. Exit");
                Console.Write("Choose an option: ");

                string? strMenu = Console.ReadLine();
                if (strMenu == null)
                    return;

                int.TryParse(strMenu, out iMenu);
                switch (iMenu)
                {
                    case 1:
                        ShowAvailableEquipment(connection);
                        break;
                    case 2:
                        RecordLoan(connection);
                        break;
                    case 3:
                        ShowActiveLoans(connection);
                        break;
                    case 4:
                        ReturnEquipment(connection);
                        break;
                    case 9:
                        Console.WriteLine("System Closing");
                        break;
                    default:
                        Console.WriteLine("Choose 1, 2, 3, 4 or 9.");
                        break;
                }
            } while (iMenu != 9);
        }

        static void SetUpDatabase(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Equipment (
                    Id INTEGER PRIMARY KEY,
                    Name TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Loans (
                    Id INTEGER PRIMARY KEY,
                    EquipmentId INTEGER NOT NULL REFERENCES Equipment(Id),
                    StudentName TEXT NOT NULL CHECK (length(StudentName) BETWEEN 1 AND 80),
                    ReturnedAt TEXT
                );

                -- A returned loan stays in the history and frees up the equipment.
                CREATE UNIQUE INDEX IF NOT EXISTS OneActiveLoan
                    ON Loans (EquipmentId) WHERE ReturnedAt IS NULL;

                INSERT OR IGNORE INTO Equipment (Id, Name)
                    VALUES (1, 'Digital camera'), (2, 'Tripod'), (3, 'Laptop');
                """;
            command.ExecuteNonQuery();
        }

        static void ShowAvailableEquipment(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, Name FROM Equipment
                WHERE Id NOT IN (SELECT EquipmentId FROM Loans WHERE ReturnedAt IS NULL)
                ORDER BY Id;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.HasRows)
                Console.WriteLine("All equipment is on loan.");

            while (reader.Read())
                Console.WriteLine(reader.GetInt32(0) + ". " + reader.GetString(1));
        }

        static void RecordLoan(SqliteConnection connection)
        {
            if (!ReadEquipmentId(out int iEquipmentId))
                return;

            Console.Write("Student name: ");
            string strStudentName = Console.ReadLine()?.Trim() ?? "";
            //Student name validation
            if (strStudentName.Length < 1 || strStudentName.Length > 80 || strStudentName.Any(char.IsControl))
            {
                Console.WriteLine("Enter a student name of 1 to 80 characters without control characters.");
                return;
            }

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO Loans (EquipmentId, StudentName)
                SELECT Id, $studentName FROM Equipment WHERE Id = $equipmentId;
                """;
            //Bind the values used by the insert
            command.Parameters.AddWithValue("$equipmentId", iEquipmentId);
            command.Parameters.AddWithValue("$studentName", strStudentName);

            try
            {
                if (command.ExecuteNonQuery() == 0)
                    Console.WriteLine("That equipment ID does not exist.");
                else
                    Console.WriteLine("Loan recorded.");
            }
            catch (SqliteException error) when (error.SqliteExtendedErrorCode == 2067)
            {
                // SQLite error 2067 means the unique index rejected the insert.
                Console.WriteLine("That equipment already has an active loan.");
            }
        }

        static void ShowActiveLoans(SqliteConnection connection)
        {
            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                SELECT Equipment.Id, Equipment.Name, Loans.StudentName
                FROM Loans JOIN Equipment ON Loans.EquipmentId = Equipment.Id
                WHERE Loans.ReturnedAt IS NULL
                ORDER BY Equipment.Id;
                """;

            using SqliteDataReader reader = command.ExecuteReader();
            if (!reader.HasRows)
                Console.WriteLine("There are no active loans.");

            while (reader.Read())
                Console.WriteLine(reader.GetInt32(0) + ". " + reader.GetString(1) + " on loan to " + reader.GetString(2));
        }

        static void ReturnEquipment(SqliteConnection connection)
        {
            if (!ReadEquipmentId(out int iEquipmentId))
                return;

            using SqliteCommand command = connection.CreateCommand();
            command.CommandText = """
                UPDATE Loans SET ReturnedAt = CURRENT_TIMESTAMP
                WHERE EquipmentId = $equipmentId AND ReturnedAt IS NULL;
                """;
            command.Parameters.AddWithValue("$equipmentId", iEquipmentId);

            if (command.ExecuteNonQuery() == 0)
                Console.WriteLine("There is no active loan for that equipment ID.");
            else
                Console.WriteLine("Equipment returned.");
        }

        static bool ReadEquipmentId(out int iEquipmentId)
        {
            Console.Write("Equipment ID: ");
            if (int.TryParse(Console.ReadLine(), out iEquipmentId) && iEquipmentId > 0)
                return true;

            Console.WriteLine("Enter a positive whole number for the equipment ID.");
            return false;
        }
    }
}
