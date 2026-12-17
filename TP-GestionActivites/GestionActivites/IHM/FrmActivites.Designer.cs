namespace GestionActivites.IHM
{
    partial class FrmActivites
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            lblTitre = new Label();
            lblRecherche = new Label();
            txtRecherche = new TextBox();
            dgvActivites = new DataGridView();
            grpSaisie = new GroupBox();
            lblId = new Label();
            txtId = new TextBox();
            lblNomCat = new Label();
            txtNomCat = new TextBox();
            lblDateDeb = new Label();
            dtpDateDeb = new DateTimePicker();
            lblDateFin = new Label();
            dtpDateFin = new DateTimePicker();
            btnNouveau = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvActivites).BeginInit();
            grpSaisie.SuspendLayout();
            SuspendLayout();
            //
            // lblTitre
            //
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(12, 9);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "Gestion des activités";
            //
            // lblRecherche
            //
            lblRecherche.AutoSize = true;
            lblRecherche.Location = new Point(12, 52);
            lblRecherche.Name = "lblRecherche";
            lblRecherche.Text = "Recherche par catégorie :";
            //
            // txtRecherche
            //
            txtRecherche.Location = new Point(170, 49);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(300, 23);
            txtRecherche.TabIndex = 0;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            //
            // dgvActivites (Zone 1 : liste en lecture seule)
            //
            dgvActivites.AllowUserToAddRows = false;
            dgvActivites.AllowUserToDeleteRows = false;
            dgvActivites.ReadOnly = true;
            dgvActivites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivites.MultiSelect = false;
            dgvActivites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActivites.Location = new Point(12, 85);
            dgvActivites.Name = "dgvActivites";
            dgvActivites.Size = new Size(520, 360);
            dgvActivites.TabIndex = 1;
            dgvActivites.CellClick += dgvActivites_CellClick;
            //
            // grpSaisie (Zone 2 : ajout et modification)
            //
            grpSaisie.Controls.Add(lblId);
            grpSaisie.Controls.Add(txtId);
            grpSaisie.Controls.Add(lblNomCat);
            grpSaisie.Controls.Add(txtNomCat);
            grpSaisie.Controls.Add(lblDateDeb);
            grpSaisie.Controls.Add(dtpDateDeb);
            grpSaisie.Controls.Add(lblDateFin);
            grpSaisie.Controls.Add(dtpDateFin);
            grpSaisie.Controls.Add(btnNouveau);
            grpSaisie.Controls.Add(btnAjouter);
            grpSaisie.Controls.Add(btnModifier);
            grpSaisie.Controls.Add(btnSupprimer);
            grpSaisie.Location = new Point(545, 80);
            grpSaisie.Name = "grpSaisie";
            grpSaisie.Size = new Size(300, 365);
            grpSaisie.TabIndex = 2;
            grpSaisie.TabStop = false;
            grpSaisie.Text = "Activité";
            //
            // lblId
            //
            lblId.AutoSize = true;
            lblId.Location = new Point(15, 30);
            lblId.Name = "lblId";
            lblId.Text = "ID :";
            //
            // txtId (lecture seule)
            //
            txtId.Location = new Point(110, 27);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(80, 23);
            txtId.TabStop = false;
            //
            // lblNomCat
            //
            lblNomCat.AutoSize = true;
            lblNomCat.Location = new Point(15, 70);
            lblNomCat.Name = "lblNomCat";
            lblNomCat.Text = "Catégorie :";
            //
            // txtNomCat
            //
            txtNomCat.Location = new Point(110, 67);
            txtNomCat.Name = "txtNomCat";
            txtNomCat.Size = new Size(175, 23);
            txtNomCat.TabIndex = 0;
            //
            // lblDateDeb
            //
            lblDateDeb.AutoSize = true;
            lblDateDeb.Location = new Point(15, 110);
            lblDateDeb.Name = "lblDateDeb";
            lblDateDeb.Text = "Date début :";
            //
            // dtpDateDeb
            //
            dtpDateDeb.Format = DateTimePickerFormat.Short;
            dtpDateDeb.Location = new Point(110, 107);
            dtpDateDeb.Name = "dtpDateDeb";
            dtpDateDeb.Size = new Size(175, 23);
            dtpDateDeb.TabIndex = 1;
            //
            // lblDateFin
            //
            lblDateFin.AutoSize = true;
            lblDateFin.Location = new Point(15, 150);
            lblDateFin.Name = "lblDateFin";
            lblDateFin.Text = "Date fin :";
            //
            // dtpDateFin
            //
            dtpDateFin.Format = DateTimePickerFormat.Short;
            dtpDateFin.Location = new Point(110, 147);
            dtpDateFin.Name = "dtpDateFin";
            dtpDateFin.Size = new Size(175, 23);
            dtpDateFin.TabIndex = 2;
            //
            // btnNouveau
            //
            btnNouveau.Location = new Point(15, 200);
            btnNouveau.Name = "btnNouveau";
            btnNouveau.Size = new Size(130, 35);
            btnNouveau.TabIndex = 3;
            btnNouveau.Text = "Nouveau";
            btnNouveau.Click += btnNouveau_Click;
            //
            // btnAjouter
            //
            btnAjouter.Location = new Point(155, 200);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(130, 35);
            btnAjouter.TabIndex = 4;
            btnAjouter.Text = "Ajouter";
            btnAjouter.Click += btnAjouter_Click;
            //
            // btnModifier
            //
            btnModifier.Location = new Point(15, 250);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(130, 35);
            btnModifier.TabIndex = 5;
            btnModifier.Text = "Modifier";
            btnModifier.Click += btnModifier_Click;
            //
            // btnSupprimer
            //
            btnSupprimer.Location = new Point(155, 250);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(130, 35);
            btnSupprimer.TabIndex = 6;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.Click += btnSupprimer_Click;
            //
            // FrmActivites
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 460);
            Controls.Add(lblTitre);
            Controls.Add(lblRecherche);
            Controls.Add(txtRecherche);
            Controls.Add(dgvActivites);
            Controls.Add(grpSaisie);
            Name = "FrmActivites";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestion des activités";
            Load += FrmActivites_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActivites).EndInit();
            grpSaisie.ResumeLayout(false);
            grpSaisie.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitre;
        private Label lblRecherche;
        private TextBox txtRecherche;
        private DataGridView dgvActivites;
        private GroupBox grpSaisie;
        private Label lblId;
        private TextBox txtId;
        private Label lblNomCat;
        private TextBox txtNomCat;
        private Label lblDateDeb;
        private DateTimePicker dtpDateDeb;
        private Label lblDateFin;
        private DateTimePicker dtpDateFin;
        private Button btnNouveau;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
    }
}
