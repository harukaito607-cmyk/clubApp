using GestionActivites.BLL;
using GestionActivites.Entities;

namespace GestionActivites.IHM
{
    // Formulaire principal : Liste + Ajout / Modification / Suppression
    // L'IHM n'appelle JAMAIS ActiviteDAL directement : elle passe par ActiviteBLL
    public partial class FrmActivites : Form
    {
        private ActiviteBLL bll;

        public FrmActivites()
        {
            InitializeComponent();
        }

        // Zone 1 : affichage de toutes les activités dès le chargement
        private void FrmActivites_Load(object sender, EventArgs e)
        {
            try
            {
                bll = new ActiviteBLL();   // ouvre la connexion vers dbact
                ChargerGrille(bll.ObtenirTous());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connexion à la base impossible : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Affichage d'une liste dans la grille + mise en forme des colonnes
        private void ChargerGrille(List<Activite> liste)
        {
            dgvActivites.DataSource = null;    // annuler le lien
            dgvActivites.DataSource = liste;   // renouveler le lien

            // Mise en forme d'un DataGridView (code donné dans l'énoncé)
            if (dgvActivites.Columns["Id"] != null)
            {
                dgvActivites.Columns["Id"].HeaderText = "ID";
                dgvActivites.Columns["Id"].Width = 60;
            }
            if (dgvActivites.Columns["NomCat"] != null)
            {
                dgvActivites.Columns["NomCat"].HeaderText = "Catégorie d'activité";
                dgvActivites.Columns["NomCat"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            if (dgvActivites.Columns["DateDeb"] != null)
            {
                dgvActivites.Columns["DateDeb"].HeaderText = "Date début";
                dgvActivites.Columns["DateDeb"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvActivites.Columns["DateFin"] != null)
            {
                dgvActivites.Columns["DateFin"].HeaderText = "Date fin";
                dgvActivites.Columns["DateFin"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        // Rafraîchir la grille (en gardant la recherche en cours)
        private void Rafraichir()
        {
            if (txtRecherche.Text.Trim() == "")
                ChargerGrille(bll.ObtenirTous());
            else
                ChargerGrille(bll.Rechercher(txtRecherche.Text));
        }

        // Vider le formulaire de saisie
        private void Vider()
        {
            txtId.Clear();
            txtNomCat.Clear();
            dtpDateDeb.Value = DateTime.Today;
            dtpDateFin.Value = DateTime.Today;
            txtNomCat.Focus();
        }

        // Vérifier que la connexion a été établie au chargement
        private bool ConnexionOk()
        {
            if (bll == null)
            {
                MessageBox.Show("Pas de connexion à la base de données.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        // Sélection : remplir le formulaire avec la ligne cliquée
        private void dgvActivites_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvActivites.CurrentRow == null) return;
            int index = dgvActivites.CurrentRow.Index;
            txtId.Text = dgvActivites.Rows[index].Cells[0].Value.ToString();
            txtNomCat.Text = dgvActivites.Rows[index].Cells[1].Value.ToString();
            dtpDateDeb.Value = DateTime.Parse(dgvActivites.Rows[index].Cells[2].Value.ToString());
            dtpDateFin.Value = DateTime.Parse(dgvActivites.Rows[index].Cells[3].Value.ToString());
        }

        // Bouton « Nouveau » : réinitialise les champs
        private void btnNouveau_Click(object sender, EventArgs e)
        {
            Vider();
        }

        // Bouton « Ajouter »
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            try
            {
                Activite a = new Activite(0, txtNomCat.Text,
                    dtpDateDeb.Value.Date, dtpDateFin.Value.Date);
                if (bll.Ajouter(a))
                {
                    Rafraichir();
                    Vider();
                    MessageBox.Show("Activité ajoutée avec succès.", "Ajout",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton « Modifier »
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            if (txtId.Text == "")
            {
                MessageBox.Show("Sélectionnez d'abord une activité dans la liste.");
                return;
            }
            try
            {
                Activite a = new Activite(Convert.ToInt32(txtId.Text), txtNomCat.Text,
                    dtpDateDeb.Value.Date, dtpDateFin.Value.Date);
                if (bll.Modifier(a))
                {
                    Rafraichir();
                    MessageBox.Show("Activité modifiée avec succès.", "Modification",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Aucune activité n'a été modifiée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton « Supprimer » (avec confirmation Oui / Non)
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (!ConnexionOk()) return;
            if (txtId.Text == "")
            {
                MessageBox.Show("Sélectionnez d'abord une activité dans la liste.");
                return;
            }
            // confirmation
            DialogResult r = MessageBox.Show("Voulez-vous supprimer l'activité « " +
                txtNomCat.Text + " » ?", "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (r == DialogResult.No) return;
            try
            {
                if (bll.Supprimer(Convert.ToInt32(txtId.Text)))
                {
                    Rafraichir();
                    Vider();
                    MessageBox.Show("Activité supprimée.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bonus 1 : recherche dynamique par nom de catégorie
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            if (bll == null) return;
            try
            {
                Rafraichir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
