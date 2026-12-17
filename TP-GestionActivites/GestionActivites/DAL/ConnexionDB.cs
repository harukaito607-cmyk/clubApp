using Npgsql;

namespace GestionActivites.DAL
{
    // Gestion centralisée de la connexion NpgsqlConnection
    public class ConnexionDB
    {
        // chaine de connexion (modifier le mot de passe selon votre PostgreSQL)
        private string constr = "host=localhost;port=5432;" +
                                "username=postgres;password=VotreMotDePasse;" +
                                "database=dbact";

        // Retourne une connexion ouverte vers la base dbact
        public NpgsqlConnection GetConnection()
        {
            NpgsqlConnection con = new NpgsqlConnection(constr);
            con.Open();
            return con;
        }
    }
}
