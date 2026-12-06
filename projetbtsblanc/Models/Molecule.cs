using System;

namespace projetbtsblanc.Models
{
  
    public class Molecule
    {
        // L'ID unique de la molécule
        public int Id { get; set; }

        // nom molécule
        public string Nom { get; set; }

        // ID et nom molécule
        public Molecule(int id, string nom)
        {
            this.Id = id;
            this.Nom = nom;
        }
    }
}