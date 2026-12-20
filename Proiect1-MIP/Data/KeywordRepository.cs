using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;

namespace Proiect1_MIP.Data
{
    internal class KeywordRepository
    {
        private readonly string _connectionString;
        private static readonly Lazy<KeywordRepository> LazySingleton = new Lazy<KeywordRepository>(() => new KeywordRepository());
        private KeywordRepository()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "blocked.db");
            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath
            }.ToString();
        }
        public static KeywordRepository Instance{
            get
            {
                return LazySingleton.Value;
            }
        }

        public async Task InitializeAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = "CREATE TABLE IF NOT EXISTS Keywords (\r\n    Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n    Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE\r\n);";
            await command.ExecuteNonQueryAsync();
        }
        public async Task<List<string>> GetAllAsync()
        {
            List<string> keywords = new List<string>();
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Keyword FROM Keywords;";
            using var reader = await command.ExecuteReaderAsync();
            while(await reader.ReadAsync())
            { 
                keywords.Add(reader.GetString(0));
            } 
            return keywords;
        }

        public async Task<bool> AddAsync(string keyword)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT OR IGNORE INTO Keywords (Keyword)\r\nVALUES ($keyword);";
            command.Parameters.AddWithValue("$keyword", keyword);
            int rezultat = await command.ExecuteNonQueryAsync();
            if(rezultat == 1)
            {
                return true;
            } else
            {
                return false;
            }
        }

        public async Task<bool> DeleteAsync(string keyword)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Keywords WHERE Keyword = $keyword";
            command.Parameters.AddWithValue("$keyword", keyword);
            int rezultat = await command.ExecuteNonQueryAsync();
            if (rezultat == 1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
