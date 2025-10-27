using MySql.Data.MySqlClient;

public static class ConexionBD
{
    private static string connectionString = "Server=localhost;Database=TransaccionesEscaneadas;Uid=root;Pwd=root;";

    public static MySqlConnection ObtenerConexion() {
        return new MySqlConnection(connectionString);
    }
}