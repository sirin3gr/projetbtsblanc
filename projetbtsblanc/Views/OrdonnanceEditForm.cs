using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using projetbtsblanc.Controllers;
using projetbtsblanc.Models;

namespace projetbtsblanc.Views
{
    public partial class OrdonnanceEditForm : Form
    {
        // Contrôleurs pour récupérer les données
        private MedecinController _medController = new MedecinController();
        private MedicamentController _medocController = new MedicamentController();
        private OrdonnanceController _ordoController = new OrdonnanceController();

        // BindingList pour synchroniser automatiquement le DataGridView
        private BindingList<Medicament> _listeMedicaments = new BindingList<Medicament>();

        // Variable privée pour stocker le patient sélectionné
        private Patient _patientConcerne;

        // Contrôles ajoutés par le code : durée du traitement et retrait d'une ligne
        private Label lblDuree;
        private NumericUpDown numDuree;
        private Button btnRetirer;

       
        public OrdonnanceEditForm()
        {
            InitializeComponent();

            // Liaison de la liste au DataGridView
            dgvMedicaments.DataSource = _listeMedicaments;

            // Remplir l'espace gris vide avec les colonnes
            dgvMedicaments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Le NumericUpDown est limité à 100 par défaut : on autorise les doses plus grandes (ex : 500 mg)
            numDose.Maximum = 10000;
            numDose.Width = 72;

            // Champ « Durée (jours) »
            lblDuree = new Label();
            lblDuree.AutoSize = true;
            lblDuree.Location = new Point(725, 17);
            lblDuree.Text = "Durée (j)";
            numDuree = new NumericUpDown();
            numDuree.Location = new Point(730, 45);
            numDuree.Size = new Size(70, 31);
            numDuree.Minimum = 1;
            numDuree.Maximum = 365;
            numDuree.Value = 7;
            Controls.Add(lblDuree);
            Controls.Add(numDuree);

            // Bouton « Retirer la ligne »
            btnRetirer = new Button();
            btnRetirer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRetirer.Location = new Point(270, 427);
            btnRetirer.Size = new Size(191, 34);
            btnRetirer.Text = "Retirer la ligne";
            btnRetirer.UseVisualStyleBackColor = true;
            btnRetirer.Click += btnRetirer_Click;
            Controls.Add(btnRetirer);

            // Configuration de l'événement de chargement
            this.Load += OrdonnanceEditForm_Load;
        }

        // Nouveau constructeur qui accepte le patient envoyé depuis PatientListForm 
        public OrdonnanceEditForm(Patient patient) : this()
        {
            this._patientConcerne = patient;
        }

        private void OrdonnanceEditForm_Load(object sender, EventArgs e)
        {
            // Chargement des listes déroulantes
            cmbMedecins.DataSource = _medController.ObtenirTousLesMedecins();
            cmbMedecins.DisplayMember = "Nom";

            cmbMedicaments.DataSource = _medocController.ObtenirTousLesMedicaments();
            cmbMedicaments.DisplayMember = "Nom";
        }

        private void btnAjouterMedoc_Click_1(object sender, EventArgs e)
        {
            // Utilisation de 'as'. Si ça échoue, ça ne crashe pas ça donne juste 'null'.
            Medicament m = cmbMedicaments.SelectedItem as Medicament;

            if (m != null)
            {
                // STOP si allergie

                //vérifie que patient concerné est selectionné
                if (_patientConcerne != null && _patientConcerne.Allergies != null)
                {
                    //parcoure les mol
                    foreach (Molecule mol in m.Molecules)
                    {
                        // on lit une chaîne de caractères (string) au lieu d'un objet
                        foreach (string nomAllergie in _patientConcerne.Allergies)
                        {
                            // On compare nomAllergie avec mol.Nom
                            if (nomAllergie.Equals(mol.Nom, StringComparison.OrdinalIgnoreCase))
                            {
                                MessageBox.Show($"ATTENTION ! Contre-indication : {mol.Nom}", "Alerte Allergie", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; 
                            }
                        }
                    }
                }

                // Un même médicament ne peut figurer qu'une fois dans une ordonnance
                foreach (Medicament deja in _listeMedicaments)
                {
                    if (deja.CodeMedicament == m.CodeMedicament)
                    {
                        MessageBox.Show("Ce médicament est déjà dans l'ordonnance. Retirez d'abord la ligne existante pour la modifier.", "Médicament déjà ajouté", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Le dosage et l'unité sont obligatoires
                if (numDose.Value <= 0)
                {
                    MessageBox.Show("Indiquez un dosage supérieur à 0.", "Dosage manquant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(cmbUnite.Text))
                {
                    MessageBox.Show("Choisissez une unité (mg, g, ml, comprimé(s)).", "Unité manquante", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // On crée une nouvelle instance pour la ligne de l'ordonnance
                Medicament medocAjoute = new Medicament(
                    m.CodeMedicament,
                    m.Nom,
                    numDose.Value.ToString("0.##"), // On récupère la valeur tapée dans le NumericUpDown
                    cmbUnite.Text   // On récupère le texte tapé/choisi dans le ComboBox
                );
                medocAjoute.DureeJours = (int)numDuree.Value;

                // Ajout à la BindingList, le DataGridView se met à jour tout seul
                _listeMedicaments.Add(medocAjoute);

                // Remise à zéro des champs pour préparer la saisie du médicament suivant
                numDose.Value = 0;
                cmbUnite.SelectedIndex = -1;
                numDuree.Value = 7;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un médicament valide dans la liste.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Retire de l'ordonnance la ligne sélectionnée dans le tableau
        private void btnRetirer_Click(object sender, EventArgs e)
        {
            if (dgvMedicaments.CurrentRow != null && dgvMedicaments.CurrentRow.DataBoundItem is Medicament ligne)
            {
                _listeMedicaments.Remove(ligne);
            }
            else
            {
                MessageBox.Show("Sélectionnez d'abord la ligne à retirer dans le tableau.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEnregistrer_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Vérifications de base
                if (cmbMedecins.SelectedItem == null) throw new Exception("Sélectionnez un médecin.");
                if (_listeMedicaments.Count == 0) throw new Exception("Ajoutez au moins un médicament dans le tableau.");
                if (_patientConcerne == null) throw new Exception("Aucun patient n'est associé à cette ordonnance.");

                // Création de l'objet Ordonnance
                Ordonnance nouvelleOrdo = new Ordonnance();
                nouvelleOrdo.DateEmission = DateTime.Now;
                nouvelleOrdo.Medecin = (Medecin)cmbMedecins.SelectedItem;

                // Association du patient sélectionné à l'ordonnance
                nouvelleOrdo.Patient = _patientConcerne;

                // Conversion de la BindingList en List pour ton modèle
                nouvelleOrdo.Medicaments = new List<Medicament>(_listeMedicaments);

                // Appel au contrôleur pour enregistrer avec la transaction
                _ordoController.EnregistrerOrdonnance(nouvelleOrdo);

                MessageBox.Show("Ordonnance enregistrée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                // Erreur de base de données : message clair, détail technique réservé au débogage
                MessageBox.Show("L'ordonnance n'a pas pu être enregistrée. Aucune donnée n'a été sauvegardée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine("Erreur SQL ordonnance : " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}