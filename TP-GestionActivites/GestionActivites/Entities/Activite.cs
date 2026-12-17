namespace GestionActivites.Entities
{
    // Classe métier qui représente une ligne de la table act.activite
    public class Activite
    {
        //  Attributs
        private int id;
        private string nomCat;
        private DateTime dateDeb;
        private DateTime dateFin;

        //   Propriétés
        public int Id
        { get { return id; } set { id = value; } }
        public string NomCat
        { get { return nomCat; } set { nomCat = value; } }
        public DateTime DateDeb
        { get { return dateDeb; } set { dateDeb = value; } }
        public DateTime DateFin
        { get { return dateFin; } set { dateFin = value; } }

        // Constructeur par défaut (sans paramètres)
        public Activite()
        {
            id = 0;
            nomCat = "";
            dateDeb = DateTime.Today;
            dateFin = DateTime.Today;
        }

        // Constructeur d'initialisation complet
        public Activite(int id, string nomCat, DateTime dateDeb, DateTime dateFin)
        {
            this.id = id;
            this.nomCat = nomCat;
            this.dateDeb = dateDeb;
            this.dateFin = dateFin;
        }
    }
}
