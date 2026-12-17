using GestionActivites.DAL;
using GestionActivites.Entities;

namespace GestionActivites.BLL
{
    // Intermédiaire obligatoire entre l'IHM et la DAL :
    // vérifie les règles de gestion avant d'appeler la DAL
    public class ActiviteBLL
    {
        private ActiviteDAL dal = new ActiviteDAL();

        // Règles 1, 2 et 3 (communes à l'ajout et à la modification)
        private void Verifier(Activite a)
        {
            // Règle 1 (Obligation) : NomCat ni vide ni composé uniquement d'espaces
            if (a.NomCat == null || a.NomCat.Trim() == "")
                throw new ArgumentException("Le nom de la catégorie est obligatoire.");

            // on enlève les espaces au début et à la fin
            a.NomCat = a.NomCat.Trim();

            // Règle 2 (Longueur max) : 60 caractères au maximum après Trim()
            if (a.NomCat.Length > 60)
                throw new ArgumentException("Le nom de la catégorie ne doit pas dépasser 60 caractères.");

            // Règle 3 (Cohérence chronologique) : DateFin >= DateDeb
            if (a.DateFin.Date < a.DateDeb.Date)
                throw new ArgumentException("La date de fin doit être postérieure ou égale à la date de début.");
        }

        // Règle 4 (Identifiant valide) : Id strictement supérieur à 0
        private void VerifierId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Identifiant invalide : sélectionnez une activité.");
        }

        // Bonus 2 (Unicité) : refuser deux activités ayant exactement le même
        // nom de catégorie sur la même période (périodes qui se chevauchent)
        private void VerifierUnicite(Activite a)
        {
            foreach (Activite x in dal.GetAll())
            {
                if (x.Id != a.Id && x.NomCat == a.NomCat &&
                    a.DateDeb.Date <= x.DateFin.Date && x.DateDeb.Date <= a.DateFin.Date)
                {
                    throw new ArgumentException("Une activité « " + a.NomCat +
                        " » existe déjà sur cette période (du " +
                        x.DateDeb.ToString("dd/MM/yyyy") + " au " +
                        x.DateFin.ToString("dd/MM/yyyy") + ").");
                }
            }
        }

        public List<Activite> ObtenirTous()
        {
            return dal.GetAll();
        }

        // Bonus 1 : recherche par nom de catégorie
        public List<Activite> Rechercher(string texte)
        {
            return dal.Rechercher(texte.Trim());
        }

        public bool Ajouter(Activite a)
        {
            Verifier(a);
            VerifierUnicite(a);
            return dal.Insert(a);
        }

        public bool Modifier(Activite a)
        {
            VerifierId(a.Id);
            Verifier(a);
            VerifierUnicite(a);
            return dal.Update(a);
        }

        public bool Supprimer(int id)
        {
            VerifierId(id);
            return dal.Delete(id);
        }
    }
}
