namespace demon.Entity
{
   //Object
    public class Departement
    {
        private static int compteur=0;
        public int Id { get; set; }
        public string Name { get; set; }
      public List<Employe> Employes { get; set; } = new List<Employe>();
        public Departement()
        {
            Id = compteur++;
            Name = "Inconnu";
        }

        public override string ToString()
        {
            return $"Departement [Id={Id}, Name={Name}, Nbre Employe={Employes.Count}]";
        }


    }
    
}