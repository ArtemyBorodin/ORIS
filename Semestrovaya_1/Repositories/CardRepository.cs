using System;
using System.Collections.Generic;
using Npgsql;

public class CardRepository
{
    private readonly string _connectionString;

    public CardRepository()
    {
        _connectionString = ConfigurationManager.Instance.Settings.ConnectionString;
    }

    public Card GetById(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "SELECT id, name, description, color, type, usage, frequency FROM cards WHERE id = @id";
        // создаю задание для бд взять строку и выполнить по этому соединению
        // зарядил ружье но ещё не выстрелил
        using var cmd = new NpgsqlCommand(sql, conn);
        // указали что на место плейсхолдера ставить в запросе
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Card
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Color = reader.GetString(3),

                Type = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Usage = reader.IsDBNull(5) ? "" : reader.GetString(5),
                Frequency = reader.IsDBNull(6) ? "" : reader.GetString(6)
            };
        }
        return null;
    }

    public List<Card> GetAll()
    {
        var cards = new List<Card>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "SELECT id, name, description, color, type, usage, frequency FROM cards ORDER BY id";
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            cards.Add(new Card
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Color = reader.GetString(3),
                
                Type = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Usage = reader.IsDBNull(5) ? "" : reader.GetString(5),
                Frequency = reader.IsDBNull(6) ? "" : reader.GetString(6)
            });
        }
        return cards;
    }

    public void Add(Card card)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "INSERT INTO cards (name, description, color, type, usage, frequency) VALUES (@name, @description, @color, @type, @usage, @frequency)"; using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@name", card.Name);
        cmd.Parameters.AddWithValue("@description", card.Description);
        cmd.Parameters.AddWithValue("@color", card.Color);
        cmd.Parameters.AddWithValue("@type", card.Type ?? "");
        cmd.Parameters.AddWithValue("@usage", card.Usage ?? "");
        cmd.Parameters.AddWithValue("@frequency", card.Frequency ?? "");

        cmd.ExecuteNonQuery();
    }

    public void Update(Card card)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "UPDATE cards SET name = @name, description = @description, color = @color WHERE id = @id";
        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@name",card.Name);
        cmd.Parameters.AddWithValue("@description", card.Description);
        cmd.Parameters.AddWithValue("@color", card.Color);
        cmd.Parameters.AddWithValue("@id", card.Id);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "DELETE FROM cards WHERE id = @id"; 
        var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();

        // ExecuteReader() читает данные и что то возвращает 
        // ExecuteNonQuery() ничего не возвращает он просто выполняет команду 
    }

    public List<Card> Search(string query)
    {
        var cards = new List<Card>();
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "SELECT id, name, description, color, type, usage, frequency FROM cards WHERE name ILIKE @query OR description ILIKE @query";

        using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@query", "%" + query + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            cards.Add(new Card
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.GetString(2),
                Color = reader.GetString(3),
                Type = reader.IsDBNull(4) ? "" : reader.GetString(4),
                Usage = reader.IsDBNull(5) ? "" : reader.GetString(5),
                Frequency = reader.IsDBNull(6) ? "" : reader.GetString(6)
            });
        }
        return cards;
    }
}