using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using projetbtsblanc.Models;
using GSB.Ordonnances.DataAccess;

namespace projetbtsblanc.DataAccess
{
    //classe DAO dédiée aux opérations sur la table MEDICAMENT 
    public class MedicamentDAO
    {

        //liste vide : contiendra les médoc finis 
        public List<Medicament> ObtenirTousLesMedicaments()
        {
            List<Medicament> liste = new();

            // Récupère les médicaments de base avec infos
            string sql = "SELECT codeMedicament, nom, dosage, unite FROM MEDICAMENT";

            // la connexion se fermera à la fin même si l'application plante au milieu
            using (MySqlConnection cnx = DbConnexion.Ouvrir())
            using (MySqlCommand cmd = new(sql, cnx)) //prépare la cmd sql
            using (MySqlDataReader r = cmd.ExecuteReader()) 
            {

                //la boucle tourne et lit les medoc un par un 
                while (r.Read())
                {
                    // Création de l'objet du médicament
                    // !=DBNull.Value : si une case est vide on remplace "" pour que ça ne crashe pas 
                    Medicament m = new Medicament(
                        r["codeMedicament"] != DBNull.Value ? r["codeMedicament"].ToString() : "",
                        r["nom"] != DBNull.Value ? r["nom"].ToString() : "",
                        r["dosage"] != DBNull.Value ? r["dosage"].ToString() : "",
                        r["unite"] != DBNull.Value ? r["unite"].ToString() : ""
                    );

                    // Recherche des molécules associées à ce médicament précis
                    // JOIN pour lier MOLECULE et CONTENIR_MOLECULE
                    //WHERE : donne les molécules liées au médoc qu'on lit
                    string sqlMolecules = @"
                SELECT m.idMolecule, m.nom 
                FROM MOLECULE m
                JOIN CONTENIR_MOLECULE cm ON m.idMolecule = cm.idMolecule 
                WHERE cm.codeMedicament = @code";

                    // On utilise une nouvelle connexion car la première lit les médicament. 
                    using (MySqlConnection cnxMol = DbConnexion.Ouvrir())
                    using (MySqlCommand cmdMol = new(sqlMolecules, cnxMol))
                    {
                        //sécurise la requête
                        cmdMol.Parameters.AddWithValue("@code", m.CodeMedicament);

                        // lance la lecture de la deuxième requête
                        using (MySqlDataReader rMol = cmdMol.ExecuteReader())
                        {
                            //tant qu'on trouve des mol pour ce 2e medoc
                            while (rMol.Read())
                            {
                                // on fabrique la molécule et on le range dans liste.Molecules 
                                m.Molecules.Add(new Molecule(
                                    Convert.ToInt32(rMol["idMolecule"]), 
                                    rMol["nom"].ToString() 
                                ));
                            }
                        }
                    }

                    // 3. On ajoute le médicament avec son nom et ses molécules à notre liste finale
                    liste.Add(m);
                }
            }
            return liste;
        }
    }
}