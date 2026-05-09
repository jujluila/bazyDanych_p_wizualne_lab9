using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using bazyDanych_lab9_p_wizualne.Models;

namespace bazyDanych_lab9_p_wizualne.Services;

public class DatabaseService
{
    private readonly string _dbPath;
    private readonly string _connectionString;

    public DatabaseService(string dbPath = "requests.db")
    {
        _dbPath = dbPath;
        _connectionString = $"Data Source={_dbPath};";
        EnsureDatabase();
    }

    private void EnsureDatabase()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Requests (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CityDate TEXT,
                NrAlbumu TEXT,
                Imie TEXT,
                Nazwisko TEXT,
                SemestrIRok TEXT,
                KierunekIStopienStudiow TEXT,
                Przedmiot TEXT,
                Punkty TEXT,
                Prowadzacy TEXT,
                Uzasadnienie TEXT,
                PodpisStudenta TEXT,
                Decyzja TEXT,
                CreatedAt DATETIME DEFAULT (datetime('now'))
            );";
        cmd.ExecuteNonQuery();
    }

    public void SaveRequest(Request r)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Requests
            (CityDate, NrAlbumu, Imie, Nazwisko, SemestrIRok, KierunekIStopienStudiow, Przedmiot, Punkty, Prowadzacy, Uzasadnienie, PodpisStudenta, Decyzja)
            VALUES (@CityDate, @NrAlbumu, @Imie, @Nazwisko, @SemestrIRok, @Kierunek, @Przedmiot, @Punkty, @Prowadzacy, @Uzasadnienie, @PodpisStudenta, @Decyzja);";

        cmd.Parameters.AddWithValue("@CityDate", r.CityDate ?? string.Empty);
        cmd.Parameters.AddWithValue("@NrAlbumu", r.NrAlbumu ?? string.Empty);
        cmd.Parameters.AddWithValue("@Imie", r.Imie ?? string.Empty);
        cmd.Parameters.AddWithValue("@Nazwisko", r.Nazwisko ?? string.Empty);
        cmd.Parameters.AddWithValue("@SemestrIRok", r.SemestrIRok ?? string.Empty);
        cmd.Parameters.AddWithValue("@Kierunek", r.KierunekIStopienStudiow ?? string.Empty);
        cmd.Parameters.AddWithValue("@Przedmiot", r.Przedmiot ?? string.Empty);
        cmd.Parameters.AddWithValue("@Punkty", r.Punkty ?? string.Empty);
        cmd.Parameters.AddWithValue("@Prowadzacy", r.Prowadzacy ?? string.Empty);
        cmd.Parameters.AddWithValue("@Uzasadnienie", r.Uzasadnienie ?? string.Empty);
        cmd.Parameters.AddWithValue("@PodpisStudenta", r.PodpisStudenta ?? string.Empty);
        cmd.Parameters.AddWithValue("@Decyzja", r.Decyzja ?? string.Empty);

        cmd.ExecuteNonQuery();
    }

    public Request LoadLastRequest()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, CityDate, NrAlbumu, Imie, Nazwisko, SemestrIRok, KierunekIStopienStudiow, Przedmiot, Punkty, Prowadzacy, Uzasadnienie, PodpisStudenta, Decyzja, CreatedAt FROM Requests ORDER BY Id DESC LIMIT 1;";
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Request
            {
                Id = reader.GetInt32(0),
                CityDate = reader.IsDBNull(1) ? null : reader.GetString(1),
                NrAlbumu = reader.IsDBNull(2) ? null : reader.GetString(2),
                Imie = reader.IsDBNull(3) ? null : reader.GetString(3),
                Nazwisko = reader.IsDBNull(4) ? null : reader.GetString(4),
                SemestrIRok = reader.IsDBNull(5) ? null : reader.GetString(5),
                KierunekIStopienStudiow = reader.IsDBNull(6) ? null : reader.GetString(6),
                Przedmiot = reader.IsDBNull(7) ? null : reader.GetString(7),
                Punkty = reader.IsDBNull(8) ? null : reader.GetString(8),
                Prowadzacy = reader.IsDBNull(9) ? null : reader.GetString(9),
                Uzasadnienie = reader.IsDBNull(10) ? null : reader.GetString(10),
                PodpisStudenta = reader.IsDBNull(11) ? null : reader.GetString(11),
                Decyzja = reader.IsDBNull(12) ? null : reader.GetString(12),
                CreatedAt = reader.IsDBNull(13) ? DateTime.MinValue : DateTime.Parse(reader.GetString(13))
            };
        }

        return null;
    }

    public List<Request> GetAllRequests()
    {
        var list = new List<Request>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT Id, CityDate, NrAlbumu, Imie, Nazwisko, SemestrIRok, KierunekIStopienStudiow, Przedmiot, Punkty, Prowadzacy, Uzasadnienie, PodpisStudenta, Decyzja, CreatedAt FROM Requests ORDER BY Id DESC;";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Request
            {
                Id = reader.GetInt32(0),
                CityDate = reader.IsDBNull(1) ? null : reader.GetString(1),
                NrAlbumu = reader.IsDBNull(2) ? null : reader.GetString(2),
                Imie = reader.IsDBNull(3) ? null : reader.GetString(3),
                Nazwisko = reader.IsDBNull(4) ? null : reader.GetString(4),
                SemestrIRok = reader.IsDBNull(5) ? null : reader.GetString(5),
                KierunekIStopienStudiow = reader.IsDBNull(6) ? null : reader.GetString(6),
                Przedmiot = reader.IsDBNull(7) ? null : reader.GetString(7),
                Punkty = reader.IsDBNull(8) ? null : reader.GetString(8),
                Prowadzacy = reader.IsDBNull(9) ? null : reader.GetString(9),
                Uzasadnienie = reader.IsDBNull(10) ? null : reader.GetString(10),
                PodpisStudenta = reader.IsDBNull(11) ? null : reader.GetString(11),
                Decyzja = reader.IsDBNull(12) ? null : reader.GetString(12),
                CreatedAt = reader.IsDBNull(13) ? DateTime.MinValue : DateTime.Parse(reader.GetString(13))
            });
        }
        return list;
    }
}
