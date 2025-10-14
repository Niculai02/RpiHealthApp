using Microsoft.Maui.Controls.PlatformConfiguration;
using RpiHealthApp.Logic.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RpiHealthApp.Logic.Managers
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection connection;
        private const string dbName = "database.db3";
        private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |
        SQLiteOpenFlags.Create |
        SQLiteOpenFlags.SharedCache;

        public DatabaseService()
        {
            Task.Run(async() => await this.Init());
        }

        async Task Init()
        {
            if (this.connection != null)
            {
                return;
            }

            string path = string.Empty;

#if ANDROID
            var b = FileSystem.Current.AppDataDirectory;
            var c = Android.App.Application.Context.GetExternalFilesDir(Android.OS.Environment.DirectoryDocuments);
            path = c.ToString();
#endif
            Console.WriteLine(path.ToString());
            if(path != string.Empty)
            {
                this.connection = new SQLiteAsyncConnection(Path.Combine(path, dbName), Flags);
                await connection.CreateTableAsync<Records>();
            }

        }

        public async Task InsertRecord(string serializedValues, int averageHr, int averageSpO2)
        {
            await Init();

            var record = new Records()
            {
                DateTime = DateTime.Now.ToString(),
                SerializedValues = serializedValues,
                AverageHeartRate = averageHr,
                AverageSpO2 = averageSpO2
            };

            var a = this.connection.InsertAsync(record).Result;
            Console.WriteLine(a);
        }

        public async Task<List<Records>> GetEntries()
        {
            await Init();

            return await this.connection.Table<Records>().ToListAsync();
        }

        public async Task<Records> GetRecord(string date)
        {
            await Init();

            return await this.connection.Table<Records>().Where(x => x.DateTime == date).FirstOrDefaultAsync();
        }
    }
}
