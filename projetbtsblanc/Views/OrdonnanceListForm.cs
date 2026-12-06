using System;
using System.Collections.Generic;
using System.Windows.Forms;
using projetbtsblanc.Controllers;
using projetbtsblanc.Models;

namespace projetbtsblanc.Views
{
    public partial class OrdonnanceListForm : Form
    {
        private OrdonnanceController _controller = new OrdonnanceController();

        // Variable pour stocker le patient dont on consulte les ordonnances
        private Patient _patientConcerne;

        // Bouton ajouté par le code pour supprimer l'ordonnance sélectionnée
        private Button btnSupprimerOrdo;

        // 1. Constructeur par défaut (utilisé par le Designer)
        public OrdonnanceListForm()
        {
            InitializeComponent();

            // Abonnement aux événements
            this.Load += OrdonnanceListForm_Load;
            dgvOrdonnances.SelectionChanged += dgvOrdonnances_SelectionChanged;

            btnSupprimerOrdo = new Button();
            btnSupprimerOrdo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSupprimerOrdo.Location = new Point(68, 500);
            btnSupprimerOrdo.Size = new Size(240, 31);
            btnSupprimerOrdo.Text = "Supprimer l'ordonnance";
            btnSupprimerOrdo.UseVisualStyleBackColor = true;
            btnSupprimerOrdo.Click += btnSupprimerOrdo_Click;
            Controls.Add(btnSupprimerOrdo);
        }

        // 2. Second constructeur pour recevoir le patient sélectionné
        public OrdonnanceListForm(Patient patient) : this()
        {
            _patientConcerne = patient;
        }

        private void OrdonnanceListForm_Load(object sender, EventArgs e)
        {
            // Configuration de base des tableaux
            dgvOrdonnances.ReadOnly = true;
            dgvLignes.ReadOnly = true;
            dgvOrdonnances.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLignes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrdonnances.AllowUserToAddRows = false;
            dgvLignes.AllowUserToAddRows = false;

            // Mode de remplissage épuré (Fill)
            dgvOrdonnances.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLignes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ChargerOrdonnances();
        }

        // Charge (ou recharge) la liste des ordonnances selon le contexte
        private void ChargerOrdonnances()
        {
            if (_patientConcerne != null)
            {
                // On adapte le titre de la fenêtre dynamiquement
                this.Text = $"Ordonnances du patient : {_patientConcerne.Prenom} {_patientConcerne.Nom}";

                // On ne charge QUE les ordonnances de ce patient
                dgvOrdonnances.DataSource = _controller.ObtenirOrdonnancesParPatient(_patientConcerne.Id);
            }
            else
            {
                this.Text = "Liste globale des ordonnances";
                dgvOrdonnances.DataSource = _controller.ObtenirToutesLesOrdonnances();
            }

            PersonnaliserColonnes();
        }

        private void btnSupprimerOrdo_Click(object sender, EventArgs e)
        {
            if (dgvOrdonnances.CurrentRow == null || !(dgvOrdonnances.CurrentRow.DataBoundItem is Ordonnance ordo))
            {
                MessageBox.Show("Sélectionnez d'abord une ordonnance dans la liste.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult reponse = MessageBox.Show(
                $"Supprimer définitivement l'ordonnance n° {ordo.Id} et toutes ses lignes de prescription ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (reponse != DialogResult.Yes) return;

            try
            {
                _controller.SupprimerOrdonnance(ordo.Id);
                ChargerOrdonnances();
            }
            catch (Exception)
            {
                MessageBox.Show("La suppression a échoué. L'ordonnance n'a pas été modifiée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvOrdonnances_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrdonnances.CurrentRow != null && dgvOrdonnances.CurrentRow.DataBoundItem is Ordonnance selectedOrdo)
            {
                // Chargement des lignes de prescription (médicaments)
                dgvLignes.DataSource = _controller.ObtenirLignes(selectedOrdo.Id);
                PersonnaliserColonnesLignes();
            }
            else
            {
                dgvLignes.DataSource = null;
            }
        }

        private void PersonnaliserColonnes()
        {
            if (dgvOrdonnances.Columns.Count == 0) return;

            // La liste des médicaments s'affichait « (Collection) » : on la masque (le détail est dans le tableau du bas)
            if (dgvOrdonnances.Columns["Medicaments"] != null) dgvOrdonnances.Columns["Medicaments"].Visible = false;

            if (dgvOrdonnances.Columns["Id"] != null) dgvOrdonnances.Columns["Id"].HeaderText = "N° Ordonnance";
            if (dgvOrdonnances.Columns["DateEmission"] != null) dgvOrdonnances.Columns["DateEmission"].HeaderText = "Date d'émission";
            if (dgvOrdonnances.Columns["Medecin"] != null) dgvOrdonnances.Columns["Medecin"].HeaderText = "Médecin";

            // CAS B : Si on est sur la fiche d'un patient précis, on masque sa propre colonne
            if (dgvOrdonnances.Columns["Patient"] != null)
            {
                if (_patientConcerne != null)
                    dgvOrdonnances.Columns["Patient"].Visible = false; // Invisible car redondant
                else
                    dgvOrdonnances.Columns["Patient"].HeaderText = "Patient";
            }
        }

        private void PersonnaliserColonnesLignes()
        {
            if (dgvLignes.Columns.Count == 0) return;

            if (dgvLignes.Columns["NomMedicament"] != null) dgvLignes.Columns["NomMedicament"].HeaderText = "Médicament";
            if (dgvLignes.Columns["Posologie"] != null) dgvLignes.Columns["Posologie"].HeaderText = "Posologie / Dose";
            if (dgvLignes.Columns["DureeJours"] != null) dgvLignes.Columns["DureeJours"].HeaderText = "Durée (jours)";
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}