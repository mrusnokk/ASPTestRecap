using ASPTestRecap.Models;
using Dapper;
using Microsoft.Data.Sqlite;

namespace ASPTestRecap
{
    public class Db
    {
        private string c = "Data Source=c.db";
        public Db() {
            using (SqliteConnection con = new SqliteConnection(c)) {
                string sql = "CREATE TABLE IF NOT EXISTS Zaznamy (Id INTEGER PRIMARY KEY AUTOINCREMENT,Psc TEXT,Okres TEXT,Phone TEXT NOT NULL,Name TEXT);";
                con.Execute(sql);
            }
        }

        public void Insert(Zaznam z) {
            using (SqliteConnection con = new SqliteConnection(c)) {
                string sql = "INSERT INTO Zaznamy(Psc,Okres,Phone,Name) VALUES(@Psc,@Okres,@Phone,@Name)";
                con.Execute(sql, new
                {
                    z.Name,
                    z.Psc,
                    z.Okres,
                    z.Phone
                });

            }
        }
    }
}
