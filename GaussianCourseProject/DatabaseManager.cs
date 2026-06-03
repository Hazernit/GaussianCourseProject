using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Data.Sqlite;
using System.IO;
using System.Windows.Forms;


namespace GaussianCourseProject
{
    public class DatabaseManager
    {
        public string DatabasePath { get; private set; }

        public DatabaseManager()
        {
            DatabasePath = "";
        }

        public void CreateNewDatabase()
        {
            string folderPath = Path.Combine(Application.StartupPath, "Databases");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = "history_" + DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss") + ".db";

            DatabasePath = Path.Combine(folderPath, fileName);

            CreateTable();
        }

        public void SelectDatabase(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new Exception("Путь к базе данных пустой.");
            }

            if (!File.Exists(path))
            {
                throw new Exception("Файл базы данных не найден.");
            }

            DatabasePath = path;

            CreateTable();
        }

        private void CreateTable()
        {
            using (SqliteConnection connection = new SqliteConnection("Data Source=" + DatabasePath))
            {
                connection.Open();

                string sql =
                    "CREATE TABLE IF NOT EXISTS Calculations (" +
                    "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                    "Size INTEGER NOT NULL, " +
                    "MatrixText TEXT NOT NULL, " +
                    "ResultText TEXT NOT NULL, " +
                    "Status TEXT NOT NULL, " +
                    "CreatedAt TEXT NOT NULL" +
                    ");";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.ExecuteNonQuery();
            }
        }

        public void SaveCalculation(CalculationRecord record)
        {
            if (string.IsNullOrWhiteSpace(DatabasePath))
            {
                throw new Exception("База данных не создана или не выбрана.");
            }

            using (SqliteConnection connection = new SqliteConnection("Data Source=" + DatabasePath))
            {
                connection.Open();

                string sql =
                    "INSERT INTO Calculations (Size, MatrixText, ResultText, Status, CreatedAt) " +
                    "VALUES (@Size, @MatrixText, @ResultText, @Status, @CreatedAt);";

                SqliteCommand command = new SqliteCommand(sql, connection);

                command.Parameters.AddWithValue("@Size", record.Size);
                command.Parameters.AddWithValue("@MatrixText", record.MatrixText);
                command.Parameters.AddWithValue("@ResultText", record.ResultText);
                command.Parameters.AddWithValue("@Status", record.Status);
                command.Parameters.AddWithValue("@CreatedAt", record.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

                command.ExecuteNonQuery();
            }
        }


        public List<CalculationRecord> GetAllCalculations()
        {
            if (string.IsNullOrWhiteSpace(DatabasePath))
            {
                throw new Exception("База данных не создана или не выбрана.");
            }

            List<CalculationRecord> records = new List<CalculationRecord>();

            using (SqliteConnection connection = new SqliteConnection("Data Source=" + DatabasePath))
            {
                connection.Open();

                string sql =
                    "SELECT Id, Size, MatrixText, ResultText, Status, CreatedAt " +
                    "FROM Calculations " +
                    "ORDER BY Id DESC;";

                SqliteCommand command = new SqliteCommand(sql, connection);

                using (SqliteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CalculationRecord record = new CalculationRecord();

                        record.Id = reader.GetInt32(0);
                        record.Size = reader.GetInt32(1);
                        record.MatrixText = reader.GetString(2);
                        record.ResultText = reader.GetString(3);
                        record.Status = reader.GetString(4);
                        record.CreatedAt = DateTime.Parse(reader.GetString(5));

                        records.Add(record);
                    }
                }
            }

            return records;
        }


        public void DeleteCalculation(int id)
        {
            if (string.IsNullOrWhiteSpace(DatabasePath))
            {
                throw new Exception("База данных не создана или не выбрана.");
            }

            using (SqliteConnection connection = new SqliteConnection("Data Source=" + DatabasePath))
            {
                connection.Open();

                string sql = "DELETE FROM Calculations WHERE Id = @Id;";

                SqliteCommand command = new SqliteCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();
            }
        }


    }
}
