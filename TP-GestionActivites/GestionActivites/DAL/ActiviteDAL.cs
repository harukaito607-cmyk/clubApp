using Npgsql;
using GestionActivites.Entities;

namespace GestionActivites.DAL
{
    // Opérations CRUD (requêtes SQL paramétrées) sur la table act.activite
    public class ActiviteDAL
    {
        private NpgsqlConnection con;

        public ActiviteDAL()
        {
            ConnexionDB cnx = new ConnexionDB();
            con = cnx.GetConnection();
        }

        // Lecture d'une ligne du curseur et création d'un objet Activite
        private Activite LireActivite(NpgsqlDataReader dr)
        {
            int id = dr.GetInt32(0);
            string nomcat = dr.GetString(1);
            DateTime datedeb = DateTime.Parse(dr.GetValue(2).ToString());
            DateTime datefin = DateTime.Parse(dr.GetValue(3).ToString());
            return new Activite(id, nomcat, datedeb, datefin);
        }

        // SELECT : retourne la liste complète des activités
        public List<Activite> GetAll()
        {
            List<Activite> liste = new List<Activite>();
            string sql = @"select id, nomcat, datedeb, datefin
                           from act.activite
                           order by id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())   // avancer sur l'enregistrement suivant
                    {
                        liste.Add(LireActivite(dr));
                    }
                }
            }
            return liste;
        }

        // SELECT avec filtre : activités dont le nom de catégorie contient le texte (Bonus)
        public List<Activite> Rechercher(string texte)
        {
            List<Activite> liste = new List<Activite>();
            string sql = @"select id, nomcat, datedeb, datefin
                           from act.activite
                           where nomcat ilike @nomcat
                           order by id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", "%" + texte + "%");
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(LireActivite(dr));
                    }
                }
            }
            return liste;
        }

        // INSERT : ajoute une activité
        public bool Insert(Activite a)
        {
            string sql = @"insert into act.activite (nomcat, datedeb, datefin)
                           values (@nomcat, @datedeb, @datefin)";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", a.NomCat);
                cmd.Parameters.AddWithValue("@datedeb", a.DateDeb);
                cmd.Parameters.AddWithValue("@datefin", a.DateFin);
                int n = cmd.ExecuteNonQuery();  // nombre de lignes touchées
                return n > 0;
            }
        }

        // UPDATE : modifie l'activité dont l'id est a.Id
        public bool Update(Activite a)
        {
            string sql = @"update act.activite
                           set nomcat=@nomcat, datedeb=@datedeb, datefin=@datefin
                           where id=@id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@nomcat", a.NomCat);
                cmd.Parameters.AddWithValue("@datedeb", a.DateDeb);
                cmd.Parameters.AddWithValue("@datefin", a.DateFin);
                cmd.Parameters.AddWithValue("@id", a.Id);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
        }

        // DELETE : supprime l'activité dont l'identifiant est id
        public bool Delete(int id)
        {
            string sql = @"delete from act.activite where id=@id";
            using (var cmd = new NpgsqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                int n = cmd.ExecuteNonQuery();
                return n > 0;
            }
        }
    }
}
