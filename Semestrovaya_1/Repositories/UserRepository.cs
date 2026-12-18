using Npgsql;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository()
    {
        _connectionString = ConfigurationManager.Instance.Settings.ConnectionString;
    }

    public User GetByLogin(string login)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        string sql = "SELECT id, login, password FROM users WHERE login = @login";
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2)
            };
        }
        return null;
    }
}